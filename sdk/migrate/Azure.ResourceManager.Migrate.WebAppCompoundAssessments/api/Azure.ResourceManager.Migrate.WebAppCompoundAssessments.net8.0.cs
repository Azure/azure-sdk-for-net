namespace Azure.ResourceManager.Migrate.WebAppCompoundAssessments
{
    public partial class AzureResourceManagerMigrateWebAppCompoundAssessmentsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateWebAppCompoundAssessmentsContext() { }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.AzureResourceManagerMigrateWebAppCompoundAssessmentsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class CompoundAssessmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>, System.Collections.IEnumerable
    {
        protected CompoundAssessmentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string compoundAssessmentName, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string compoundAssessmentName, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> Get(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> GetAsync(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> GetIfExists(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> GetIfExistsAsync(string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class CompoundAssessmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>
    {
        public CompoundAssessmentData() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CompoundAssessmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected CompoundAssessmentResource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string compoundAssessmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri> DownloadUri(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>> DownloadUriAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryCollection GetWebAppCompoundAssessmentSummaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> GetWebAppCompoundAssessmentSummary(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>> GetWebAppCompoundAssessmentSummaryAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class MigrateWebAppCompoundAssessmentsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> GetCompoundAssessment(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> GetCompoundAssessmentAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource GetCompoundAssessmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentCollection GetCompoundAssessments(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource GetWebAppCompoundAssessmentSummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class WebAppCompoundAssessmentSummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>, System.Collections.IEnumerable
    {
        protected WebAppCompoundAssessmentSummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> Get(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>> GetAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> GetIfExists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>> GetIfExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WebAppCompoundAssessmentSummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>
    {
        internal WebAppCompoundAssessmentSummaryData() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppCompoundAssessmentSummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppCompoundAssessmentSummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string compoundAssessmentName, string summaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Mocking
{
    public partial class MockableMigrateWebAppCompoundAssessmentsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWebAppCompoundAssessmentsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource GetCompoundAssessmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryResource GetWebAppCompoundAssessmentSummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateWebAppCompoundAssessmentsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWebAppCompoundAssessmentsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource> GetCompoundAssessment(string projectName, string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentResource>> GetCompoundAssessmentAsync(string projectName, string compoundAssessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentCollection GetCompoundAssessments(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models
{
    public static partial class ArmMigrateWebAppCompoundAssessmentsModelFactory
    {
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.CompoundAssessmentData CompoundAssessmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails CompoundAssessmentDetails(System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus status = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties CompoundAssessmentProperties(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds targetAssessmentArmIds = null, string fallbackMachineAssessmentArmId = null, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails details = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon CostDetailsCommon(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions? savingOptions = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType> costDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary DiscoveredLightSummary(int numberOfWebApps = 0, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType> numberOfWebAppsPerType = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType> numberOfWebServersPerType = null, int numberOfWebServers = 0, int numberOfServers = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri DownloadUri(string assessmentReportUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent DownloadUrlContent() { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails ManagementDetails(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType? name = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails MigrationDetails(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType? migrationType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon NameValuePairCloudSuitabilityCommon(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon? name = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon?), int? value = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType NameValuePairCostType(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType? name = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType NameValuePairSavingsType(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType? name = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon SavingsDetailsCommon(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions? savingOptions = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType> savingsDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails SourceDetails(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource? sourceName = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType? sourceType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform? platform = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds TargetAssessmentArmIds(string aks = null, string azureAppService = null, string azureAppServiceContainer = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails TargetDetails(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget? targetName = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType? targetType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform? platform = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair TargetSourcePair(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource? sourceRef = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget? targetRef = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget?), int? sourceCount = default(int?), int? targetCount = default(int?), Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails migrationDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails> managementDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon> costDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon> savingsDetails = null, double? confidenceScore = default(double?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.WebAppCompoundAssessmentSummaryData WebAppCompoundAssessmentSummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties WebAppCompoundAssessmentSummaryProperties(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType? summaryType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType?), string summaryName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails> sources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails> targets = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair> targetSourceMapping = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon> costComponents = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon> savingsComponents = null, string assessmentName = null, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary discoveredLightSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType WebAppsPerType(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType webAppType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType), int count = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType WebServersPerType(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType webServerType = default(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType), int count = 0) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentSource : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource IIS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource MySQLServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource OracleDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource OracleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource SAPInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource SpringbootApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource SqlInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource TomCat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource WebApps { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentStatus : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Created { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Deleted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Invalid { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus OutDated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus OutOfSync { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Running { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Updated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureManagementOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureManagementOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType AUM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType AzMon { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType AzureBackup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType SCOMMI { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureTarget : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureTarget(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AKS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget Avs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AzureAppService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AzureAppServiceContainer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AzureSQLVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget AzureVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget FlexServerPG { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget MySQLAzureFlexServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget OracleIaasVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget SAPAzureInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget SqlMI { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudSuitabilityCommon : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudSuitabilityCommon(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon ConditionallySuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon NotSuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon ReadinessUnknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon Suitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon SuitableWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CompoundAssessmentDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>
    {
        internal CompoundAssessmentDetails() { }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentStatus Status { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CompoundAssessmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>
    {
        public CompoundAssessmentProperties(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds targetAssessmentArmIds) { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentDetails Details { get { throw null; } }
        public string FallbackMachineAssessmentArmId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds TargetAssessmentArmIds { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CompoundAssessmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CostDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>
    {
        internal CostDetailsCommon() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType> CostDetail { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions? SavingOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CostType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CostType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType DataProtectionService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonitoringService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyAvsExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyAvsNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyBandwidthCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyComputeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyLicensingCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyLinuxAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyManagementCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyPremiumStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyStandardHddStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyStandardSsdStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyUltraDiskCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType MonthlyUltraStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType PatchingService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType TotalMonthlyCost { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DiscoveredLightSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>
    {
        internal DiscoveredLightSummary() { }
        public int NumberOfServers { get { throw null; } }
        public int NumberOfWebApps { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType> NumberOfWebAppsPerType { get { throw null; } }
        public int NumberOfWebServers { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType> NumberOfWebServersPerType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DownloadUri : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>
    {
        internal DownloadUri() { }
        public string AssessmentReportUri { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUri>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DownloadUrlContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>
    {
        public DownloadUrlContent() { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DownloadUrlContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagementDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>
    {
        internal ManagementDetails() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureManagementOfferingType? Name { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateWorkloadType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateWorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Host { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType ManagementServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrationDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>
    {
        internal MigrationDetails() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType? MigrationType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationPlatform : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationPlatform(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform IaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform PaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform SaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class NameValuePairCloudSuitabilityCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>
    {
        internal NameValuePairCloudSuitabilityCommon() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CloudSuitabilityCommon? Name { get { throw null; } }
        public int? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCostType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>
    {
        internal NameValuePairCostType() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairCostType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairSavingsType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>
    {
        internal NameValuePairSavingsType() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SavingsDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>
    {
        internal SavingsDetailsCommon() { }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions? SavingOptions { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.NameValuePairSavingsType> SavingsDetail { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingsOptions : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingsOptions(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions CustomAzureOfferCode { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions RI1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions RI3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions SavingsPlan3Year { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsOptions right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingsType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingsType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType MonthlyAhubSqlCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType MonthlyVcfByolCostDifference { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SourceDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>
    {
        internal SourceDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource? SourceName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType? SourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SummaryType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SummaryType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType Strategy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType Target { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TargetAssessmentArmIds : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>
    {
        public TargetAssessmentArmIds() { }
        public string Aks { get { throw null; } set { } }
        public string AzureAppService { get { throw null; } set { } }
        public string AzureAppServiceContainer { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetAssessmentArmIds>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>
    {
        internal TargetDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget? TargetName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrateWorkloadType? TargetType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetSourcePair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>
    {
        internal TargetSourcePair() { }
        public double? ConfidenceScore { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon> CostDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.ManagementDetails> ManagementDetails { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.MigrationDetails MigrationDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon> SavingsDetails { get { throw null; } }
        public int? SourceCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AssessmentSource? SourceRef { get { throw null; } }
        public int? TargetCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.AzureTarget? TargetRef { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppCompoundAssessmentSummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>
    {
        internal WebAppCompoundAssessmentSummaryProperties() { }
        public string AssessmentName { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.CostDetailsCommon> CostComponents { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.DiscoveredLightSummary DiscoveredLightSummary { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SavingsDetailsCommon> SavingsComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SourceDetails> Sources { get { throw null; } }
        public string SummaryName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.SummaryType? SummaryType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetDetails> Targets { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.TargetSourcePair> TargetSourceMapping { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppCompoundAssessmentSummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppsPerType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>
    {
        internal WebAppsPerType() { }
        public int Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType WebAppType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppsPerType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType ASPNET { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType Java { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebAppType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebServersPerType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>
    {
        internal WebServersPerType() { }
        public int Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType WebServerType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServersPerType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebServerType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebServerType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType IIS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType Tomcat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType left, Azure.ResourceManager.Migrate.WebAppCompoundAssessments.Models.WebServerType right) { throw null; }
        public override string ToString() { throw null; }
    }
}

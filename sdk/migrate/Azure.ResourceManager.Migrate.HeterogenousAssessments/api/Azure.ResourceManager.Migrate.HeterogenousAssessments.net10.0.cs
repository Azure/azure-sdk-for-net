namespace Azure.ResourceManager.Migrate.HeterogenousAssessments
{
    public partial class AzureResourceManagerMigrateHeterogenousAssessmentsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateHeterogenousAssessmentsContext() { }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.AzureResourceManagerMigrateHeterogenousAssessmentsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class HeterogeneousAssessmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>, System.Collections.IEnumerable
    {
        protected HeterogeneousAssessmentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> Get(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> GetAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> GetIfExists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> GetIfExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class HeterogeneousAssessmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>
    {
        public HeterogeneousAssessmentData() { }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HeterogeneousAssessmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected HeterogeneousAssessmentResource() { }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryCollection GetHeterogeneousAssessmentSummaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> GetHeterogeneousAssessmentSummary(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>> GetHeterogeneousAssessmentSummaryAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class HeterogeneousAssessmentSummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>, System.Collections.IEnumerable
    {
        protected HeterogeneousAssessmentSummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> Get(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>> GetAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> GetIfExists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>> GetIfExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class HeterogeneousAssessmentSummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>
    {
        internal HeterogeneousAssessmentSummaryData() { }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HeterogeneousAssessmentSummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected HeterogeneousAssessmentSummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string summaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class MigrateHeterogenousAssessmentsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> GetHeterogeneousAssessment(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> GetHeterogeneousAssessmentAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource GetHeterogeneousAssessmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentCollection GetHeterogeneousAssessments(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource GetHeterogeneousAssessmentSummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.HeterogenousAssessments.Mocking
{
    public partial class MockableMigrateHeterogenousAssessmentsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateHeterogenousAssessmentsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource GetHeterogeneousAssessmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryResource GetHeterogeneousAssessmentSummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateHeterogenousAssessmentsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateHeterogenousAssessmentsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource> GetHeterogeneousAssessment(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentResource>> GetHeterogeneousAssessmentAsync(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentCollection GetHeterogeneousAssessments(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.HeterogenousAssessments.Models
{
    public static partial class ArmMigrateHeterogenousAssessmentsModelFactory
    {
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent CostComponent(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName? name = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName?), float? value = default(float?), string description = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentData HeterogeneousAssessmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties HeterogeneousAssessmentProperties(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState?), System.Collections.Generic.IEnumerable<string> assessmentArmIds = null, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus? status = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus?), System.DateTimeOffset? lastCalculatedOn = default(System.DateTimeOffset?), float? confidenceRatingInPercentage = default(float?), string azureLocation = null, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion?), string schemaVersion = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.HeterogeneousAssessmentSummaryData HeterogeneousAssessmentSummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties HeterogeneousAssessmentSummaryProperties(string assessmentName = null, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType? summaryType = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries> migrationPaths = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null, float? confidenceScore = default(float?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent> costComponents = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent> savingComponent = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries MigrationTypeSummaries(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType? migrationType = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType?), Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform? platform = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon NameValuePairCloudSuitabilityCommon(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon? name = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon?), int? value = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent SavingComponent(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName? name = default(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName?), float? value = default(float?), string description = null) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentSizingCriterion : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentSizingCriterion(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion AsOnPremises { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion PerformanceBased { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentStatus : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Created { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Deleted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Invalid { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus OutDated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus OutOfSync { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Running { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus Updated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudSuitabilityCommon : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudSuitabilityCommon(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon ConditionallySuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon NotSuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon ReadinessUnknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon Suitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon SuitableWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CostComponent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>
    {
        internal CostComponent() { }
        public string Description { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CostComponentName : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CostComponentName(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName MonthlyVcfByolCostDifference { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponentName right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class HeterogeneousAssessmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>
    {
        public HeterogeneousAssessmentProperties() { }
        public System.Collections.Generic.IList<string> AssessmentArmIds { get { throw null; } }
        public string AzureLocation { get { throw null; } }
        public float? ConfidenceRatingInPercentage { get { throw null; } }
        public System.DateTimeOffset? LastCalculatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string SchemaVersion { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentSizingCriterion? SizingCriterion { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.AssessmentStatus? Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HeterogeneousAssessmentSummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>
    {
        internal HeterogeneousAssessmentSummaryProperties() { }
        public string AssessmentName { get { throw null; } }
        public float? ConfidenceScore { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CostComponent> CostComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries> MigrationPaths { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent> SavingComponent { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType? SummaryType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.HeterogeneousAssessmentSummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationPlatform : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationPlatform(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform IaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform PaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform SaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationType : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrationTypeSummaries : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>
    {
        internal MigrationTypeSummaries() { }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationType? MigrationType { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationPlatform? Platform { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.MigrationTypeSummaries>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCloudSuitabilityCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>
    {
        internal NameValuePairCloudSuitabilityCommon() { }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.CloudSuitabilityCommon? Name { get { throw null; } }
        public int? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SavingComponent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>
    {
        internal SavingComponent() { }
        public string Description { get { throw null; } }
        public Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingComponentName : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingComponentName(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SavingComponentName right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SummaryType : System.IEquatable<Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SummaryType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType Strategy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType Target { get { throw null; } }
        public static Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.HeterogenousAssessments.Models.SummaryType right) { throw null; }
        public override string ToString() { throw null; }
    }
}

namespace Azure.Monitor.CloudHealth
{
    public partial class AzureMonitorCloudHealthContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureMonitorCloudHealthContext() { }
        public static Azure.Monitor.CloudHealth.AzureMonitorCloudHealthContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudHealthAggregationType : System.IEquatable<Azure.Monitor.CloudHealth.CloudHealthAggregationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudHealthAggregationType(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationType BestOf { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationType MaxNotHealthy { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationType MinHealthy { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationType WorstOf { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.CloudHealthAggregationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.CloudHealthAggregationType left, Azure.Monitor.CloudHealth.CloudHealthAggregationType right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthAggregationType (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthAggregationType? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.CloudHealthAggregationType left, Azure.Monitor.CloudHealth.CloudHealthAggregationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudHealthAggregationUnit : System.IEquatable<Azure.Monitor.CloudHealth.CloudHealthAggregationUnit>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudHealthAggregationUnit(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationUnit Absolute { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthAggregationUnit Percentage { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.CloudHealthAggregationUnit other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.CloudHealthAggregationUnit left, Azure.Monitor.CloudHealth.CloudHealthAggregationUnit right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthAggregationUnit (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthAggregationUnit? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.CloudHealthAggregationUnit left, Azure.Monitor.CloudHealth.CloudHealthAggregationUnit right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CloudHealthAnnotation : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>
    {
        internal CloudHealthAnnotation() { }
        public System.Collections.Generic.IDictionary<string, string> AnnotationDetails { get { throw null; } }
        public string AnnotationId { get { throw null; } }
        public System.DateTimeOffset CreatedOn { get { throw null; } }
        public string Description { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.CloudHealthAnnotation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.CloudHealthAnnotation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.CloudHealthAnnotation System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.CloudHealthAnnotation System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.CloudHealthAnnotation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CloudHealthDataPlaneClient
    {
        protected CloudHealthDataPlaneClient() { }
        [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
        public CloudHealthDataPlaneClient(Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientSettings settings) { }
        public CloudHealthDataPlaneClient(System.Uri endpoint, Azure.Core.TokenCredential credential) { }
        public CloudHealthDataPlaneClient(System.Uri endpoint, Azure.Core.TokenCredential credential, Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientOptions options) { }
        public virtual Azure.Core.Pipeline.HttpPipeline Pipeline { get { throw null; } }
        public virtual Azure.Pageable<System.BinaryData> GetDataAnnotations(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Monitor.CloudHealth.CloudHealthAnnotation> GetDataAnnotations(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetDataAnnotationsAsync(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Monitor.CloudHealth.CloudHealthAnnotation> GetDataAnnotationsAsync(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetEntity(string entityName, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot> GetEntity(string entityName, System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetEntityAsync(string entityName, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>> GetEntityAsync(string entityName, System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetEntityDiagnosis(string entityName, int? maxDepth, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Monitor.CloudHealth.EntityDiagnosisFragment> GetEntityDiagnosis(string entityName, int? maxDepth = default(int?), System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetEntityDiagnosisAsync(string entityName, int? maxDepth, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Monitor.CloudHealth.EntityDiagnosisFragment> GetEntityDiagnosisAsync(string entityName, int? maxDepth = default(int?), System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetHealthAnalysis(string entityName, System.Collections.Generic.IEnumerable<string> lookbacks, System.DateTimeOffset? endsOn, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult> GetHealthAnalysis(string entityName, System.Collections.Generic.IEnumerable<string> lookbacks, System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetHealthAnalysisAsync(string entityName, System.Collections.Generic.IEnumerable<string> lookbacks, System.DateTimeOffset? endsOn, System.DateTimeOffset? timestamp, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>> GetHealthAnalysisAsync(string entityName, System.Collections.Generic.IEnumerable<string> lookbacks, System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.DateTimeOffset? timestamp = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetHealthStateHistory(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Monitor.CloudHealth.EntityHealthStatePeriod> GetHealthStateHistory(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetHealthStateHistoryAsync(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Monitor.CloudHealth.EntityHealthStatePeriod> GetHealthStateHistoryAsync(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetHealthStateTransitions(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Monitor.CloudHealth.HealthStateTransition> GetHealthStateTransitions(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetHealthStateTransitionsAsync(string entityName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Monitor.CloudHealth.HealthStateTransition> GetHealthStateTransitionsAsync(string entityName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetSignalHistory(string entityName, string signalName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Monitor.CloudHealth.SignalHistoryDataPoint> GetSignalHistory(string entityName, string signalName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetSignalHistoryAsync(string entityName, string signalName, System.DateTimeOffset? startsOn, System.DateTimeOffset? endsOn, int? maxPageSize, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Monitor.CloudHealth.SignalHistoryDataPoint> GetSignalHistoryAsync(string entityName, string signalName, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), int? maxPageSize = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetStatus(Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Monitor.CloudHealth.HealthModelStatus> GetStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetStatusAsync(Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Monitor.CloudHealth.HealthModelStatus>> GetStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response IngestHealthReport(string entityName, Azure.Core.RequestContent content, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response<Azure.Monitor.CloudHealth.IngestHealthReportResult> IngestHealthReport(string entityName, Azure.Monitor.CloudHealth.HealthReport body, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> IngestHealthReportAsync(string entityName, Azure.Core.RequestContent content, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Monitor.CloudHealth.IngestHealthReportResult>> IngestHealthReportAsync(string entityName, Azure.Monitor.CloudHealth.HealthReport body, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public static partial class CloudHealthDataPlaneClientHostExtensions
    {
        public static System.ClientModel.Primitives.IClientBuilder AddCloudHealthDataPlaneClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddCloudHealthDataPlaneClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName, System.Action<Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientSettings> configureSettings) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCloudHealthDataPlaneClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCloudHealthDataPlaneClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName, System.Action<Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientSettings> configureSettings) { throw null; }
    }
    public partial class CloudHealthDataPlaneClientOptions : Azure.Core.ClientOptions
    {
        public CloudHealthDataPlaneClientOptions(Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientOptions.ServiceVersion version = Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientOptions.ServiceVersion.V2026_10_01_Preview) { }
        public enum ServiceVersion
        {
            V2026_10_01_Preview = 1,
        }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public partial class CloudHealthDataPlaneClientSettings : System.ClientModel.Primitives.ClientSettings
    {
        public CloudHealthDataPlaneClientSettings() { }
        public System.Uri Endpoint { get { throw null; } set { } }
        public Azure.Monitor.CloudHealth.CloudHealthDataPlaneClientOptions Options { get { throw null; } set { } }
        protected override void BindCore(Microsoft.Extensions.Configuration.IConfigurationSection section) { }
    }
    public static partial class CloudHealthModelFactory
    {
        public static Azure.Monitor.CloudHealth.CloudHealthAnnotation CloudHealthAnnotation(string annotationId = null, System.DateTimeOffset createdOn = default(System.DateTimeOffset), string description = null, System.Collections.Generic.IDictionary<string, string> annotationDetails = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound EntityDiagnosisAggregationBound(double value = 0, bool isInclusive = false) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation EntityDiagnosisAggregationCalculation(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric metric = default(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric), double? value = default(double?), Azure.Monitor.CloudHealth.CloudHealthAggregationUnit? unit = default(Azure.Monitor.CloudHealth.CloudHealthAggregationUnit?), Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand classificationBand = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand EntityDiagnosisAggregationClassificationBand(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound lowerBound = null, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound upperBound = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence EntityDiagnosisAggregationEvidence(Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation effectiveAggregation = null, Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts inputCounts = null, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation calculation = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts EntityDiagnosisAggregationInputCounts(int total = 0, int evaluated = 0, int healthy = 0, int degraded = 0, int unhealthy = 0, int unknown = 0) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence EntityDiagnosisDependencyEvidence(string entityName = null, Azure.Monitor.CloudHealth.CloudHealthState contributedHealthState = default(Azure.Monitor.CloudHealth.CloudHealthState), Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary? boundary = default(Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary?), Azure.Core.ResourceIdentifier azureResourceId = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence EntityDiagnosisEntityEvidence(Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), System.DateTimeOffset? lastHealthTransitionOn = default(System.DateTimeOffset?), Azure.Monitor.CloudHealth.EntityDiagnosisOutcome outcome = default(Azure.Monitor.CloudHealth.EntityDiagnosisOutcome), System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory> determiningInputCategories = null, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence> signals = null, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence> dependencies = null, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence dependencyAggregation = null, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence> signalGroupAggregations = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisFragment EntityDiagnosisFragment(string entityName = null, Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence evidence = null, string parentEntityName = null, Azure.Monitor.CloudHealth.CloudHealthState? contributedHealthState = default(Azure.Monitor.CloudHealth.CloudHealthState?), System.Collections.Generic.IEnumerable<string> nonContributingDependencyNames = null, Azure.Core.ResourceIdentifier azureResourceId = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence EntityDiagnosisSignalEvidence(Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind kind = default(Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind), string signalName = null, Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory history = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence EntityDiagnosisSignalGroupAggregationEvidence(string name = null, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence aggregation = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory EntityDiagnosisSignalHistory(Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus status = default(Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus), bool isTruncated = false, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint> value = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint EntityDiagnosisSignalHistoryPoint(System.DateTimeOffset occurredOn = default(System.DateTimeOffset), Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), double? value = default(double?)) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration EntityDiagnosticAggregationConfiguration(Azure.Monitor.CloudHealth.CloudHealthAggregationType aggregationType = default(Azure.Monitor.CloudHealth.CloudHealthAggregationType), double? degradedThreshold = default(double?), double? unhealthyThreshold = default(double?), Azure.Monitor.CloudHealth.CloudHealthAggregationUnit? unit = default(Azure.Monitor.CloudHealth.CloudHealthAggregationUnit?), bool shouldIgnoreUnknown = false) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation EntityDiagnosticEffectiveAggregation(Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration configuration = null, Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution resolution = default(Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution)) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput EntityDiagnosticHealthInput(string name = null, Azure.Monitor.CloudHealth.CloudHealthState effectiveHealthState = default(Azure.Monitor.CloudHealth.CloudHealthState)) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup EntityDiagnosticSignalAggregationGroup(string name = null, System.Collections.Generic.IEnumerable<string> members = null, Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation effectiveAggregation = null, Azure.Monitor.CloudHealth.CloudHealthState aggregatedHealthState = default(Azure.Monitor.CloudHealth.CloudHealthState), System.Collections.Generic.IEnumerable<string> unresolvedMembers = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot EntityDiagnosticSnapshot(string entityName = null, Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), System.DateTimeOffset? lastHealthTransitionOn = default(System.DateTimeOffset?), Azure.Monitor.CloudHealth.EntityTransitionReason? lastHealthTransitionReason = default(Azure.Monitor.CloudHealth.EntityTransitionReason?), Azure.Monitor.CloudHealth.EntityImpact impact = default(Azure.Monitor.CloudHealth.EntityImpact), System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput> signalInputs = null, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput> dependencyInputs = null, Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation effectiveDependencyAggregation = null, System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup> signalAggregationGroups = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult EntityHealthAnalysisQueryResult(System.Collections.Generic.IEnumerable<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult> value = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthAnalysisResult EntityHealthAnalysisResult(System.TimeSpan lookback = default(System.TimeSpan), System.DateTimeOffset startsOn = default(System.DateTimeOffset), System.DateTimeOffset endsOn = default(System.DateTimeOffset), Azure.Monitor.CloudHealth.EntityHealthStateDurations stateDurations = null, Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis objective = null) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis EntityHealthObjectiveAnalysis(System.DateTimeOffset objectiveResolvedOn = default(System.DateTimeOffset), Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus evaluationStatus = default(Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus), float? healthObjective = default(float?), double? allowedNonHealthyPercent = default(double?), double? actualNonHealthyPercent = default(double?), double? exceededNonHealthyPercent = default(double?), System.TimeSpan? allowedNonHealthyDuration = default(System.TimeSpan?), System.TimeSpan actualNonHealthyDuration = default(System.TimeSpan), System.TimeSpan? exceededNonHealthyDuration = default(System.TimeSpan?), bool? isMet = default(bool?)) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthStateDurations EntityHealthStateDurations(System.TimeSpan healthy = default(System.TimeSpan), System.TimeSpan degraded = default(System.TimeSpan), System.TimeSpan unhealthy = default(System.TimeSpan), System.TimeSpan unknown = default(System.TimeSpan)) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthStatePeriod EntityHealthStatePeriod(Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.Monitor.CloudHealth.HealthModelStatus HealthModelStatus(string rootEntityName = null, bool hasHealthModel = false, Azure.Monitor.CloudHealth.CloudHealthState? healthModelState = default(Azure.Monitor.CloudHealth.CloudHealthState?)) { throw null; }
        public static Azure.Monitor.CloudHealth.HealthReport HealthReport(string signalName = null, string displayName = null, Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), double? value = default(double?), Azure.Monitor.CloudHealth.HealthReportEvaluationRule evaluationRules = null, int? expiresInMinutes = default(int?), string additionalContext = null) { throw null; }
        public static Azure.Monitor.CloudHealth.HealthReportEvaluationRule HealthReportEvaluationRule(Azure.Monitor.CloudHealth.HealthReportThresholdRule degradedRule = null, Azure.Monitor.CloudHealth.HealthReportThresholdRule unhealthyRule = null) { throw null; }
        public static Azure.Monitor.CloudHealth.HealthReportThresholdRule HealthReportThresholdRule(Azure.Monitor.CloudHealth.SignalOperator @operator = default(Azure.Monitor.CloudHealth.SignalOperator), double? threshold = default(double?)) { throw null; }
        public static Azure.Monitor.CloudHealth.HealthStateTransition HealthStateTransition(Azure.Monitor.CloudHealth.CloudHealthState previousState = default(Azure.Monitor.CloudHealth.CloudHealthState), Azure.Monitor.CloudHealth.CloudHealthState newState = default(Azure.Monitor.CloudHealth.CloudHealthState), System.DateTimeOffset occurredOn = default(System.DateTimeOffset), string reason = null) { throw null; }
        public static Azure.Monitor.CloudHealth.IngestHealthReportResult IngestHealthReportResult(bool isAccepted = false) { throw null; }
        public static Azure.Monitor.CloudHealth.SignalHistoryDataPoint SignalHistoryDataPoint(System.DateTimeOffset occurredOn = default(System.DateTimeOffset), double? value = default(double?), Azure.Monitor.CloudHealth.CloudHealthState healthState = default(Azure.Monitor.CloudHealth.CloudHealthState), string additionalContext = null) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudHealthState : System.IEquatable<Azure.Monitor.CloudHealth.CloudHealthState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudHealthState(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.CloudHealthState Degraded { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthState Healthy { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthState Unhealthy { get { throw null; } }
        public static Azure.Monitor.CloudHealth.CloudHealthState Unknown { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.CloudHealthState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.CloudHealthState left, Azure.Monitor.CloudHealth.CloudHealthState right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthState (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.CloudHealthState? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.CloudHealthState left, Azure.Monitor.CloudHealth.CloudHealthState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosisAggregationBound : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>
    {
        internal EntityDiagnosisAggregationBound() { }
        public bool IsInclusive { get { throw null; } }
        public double Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisAggregationCalculation : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>
    {
        internal EntityDiagnosisAggregationCalculation() { }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand ClassificationBand { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric Metric { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthAggregationUnit? Unit { get { throw null; } }
        public double? Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisAggregationClassificationBand : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>
    {
        internal EntityDiagnosisAggregationClassificationBand() { }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound LowerBound { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationBound UpperBound { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationClassificationBand>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisAggregationEvidence : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>
    {
        internal EntityDiagnosisAggregationEvidence() { }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationCalculation Calculation { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation EffectiveAggregation { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts InputCounts { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisAggregationInputCounts : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>
    {
        internal EntityDiagnosisAggregationInputCounts() { }
        public int Degraded { get { throw null; } }
        public int Evaluated { get { throw null; } }
        public int Healthy { get { throw null; } }
        public int Total { get { throw null; } }
        public int Unhealthy { get { throw null; } }
        public int Unknown { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationInputCounts>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisAggregationMetric : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisAggregationMetric(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric BestInputHealthState { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric HealthyInputs { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric NotHealthyInputs { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric WorstInputHealthState { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric left, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric left, Azure.Monitor.CloudHealth.EntityDiagnosisAggregationMetric right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisDependencyBoundary : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisDependencyBoundary(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary Cycle { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary Deferred { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary HealthUnknown { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary MaxDepth { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary Shared { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary Unavailable { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary left, Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary left, Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosisDependencyEvidence : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>
    {
        internal EntityDiagnosisDependencyEvidence() { }
        public Azure.Core.ResourceIdentifier AzureResourceId { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisDependencyBoundary? Boundary { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState ContributedHealthState { get { throw null; } }
        public string EntityName { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisDeterminingInputCategory : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisDeterminingInputCategory(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory Dependency { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory Signal { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory SignalGroup { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory left, Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory left, Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosisEntityEvidence : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>
    {
        internal EntityDiagnosisEntityEvidence() { }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosisDependencyEvidence> Dependencies { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence DependencyAggregation { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosisDeterminingInputCategory> DeterminingInputCategories { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public System.DateTimeOffset? LastHealthTransitionOn { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisOutcome Outcome { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence> SignalGroupAggregations { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence> Signals { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisFragment : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>
    {
        internal EntityDiagnosisFragment() { }
        public Azure.Core.ResourceIdentifier AzureResourceId { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState? ContributedHealthState { get { throw null; } }
        public string EntityName { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisEntityEvidence Evidence { get { throw null; } }
        public System.Collections.Generic.IList<string> NonContributingDependencyNames { get { throw null; } }
        public string ParentEntityName { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisFragment JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisFragment PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisFragment System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisFragment System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisFragment>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisOutcome : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisOutcome>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisOutcome(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisOutcome AggregationOnly { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisOutcome ContributingInputsAndAggregation { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisOutcome EvaluationPending { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisOutcome HealthUnknown { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisOutcome NoActiveDegradation { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisOutcome other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisOutcome left, Azure.Monitor.CloudHealth.EntityDiagnosisOutcome right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisOutcome (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisOutcome? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisOutcome left, Azure.Monitor.CloudHealth.EntityDiagnosisOutcome right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosisSignalEvidence : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>
    {
        internal EntityDiagnosisSignalEvidence() { }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory History { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind Kind { get { throw null; } }
        public string SignalName { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalEvidence>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisSignalGroupAggregationEvidence : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>
    {
        internal EntityDiagnosisSignalGroupAggregationEvidence() { }
        public Azure.Monitor.CloudHealth.EntityDiagnosisAggregationEvidence Aggregation { get { throw null; } }
        public string Name { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalGroupAggregationEvidence>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisSignalHistory : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>
    {
        internal EntityDiagnosisSignalHistory() { }
        public bool IsTruncated { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus Status { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint> Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistory>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosisSignalHistoryPoint : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>
    {
        internal EntityDiagnosisSignalHistoryPoint() { }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public System.DateTimeOffset OccurredOn { get { throw null; } }
        public double? Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryPoint>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisSignalHistoryStatus : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisSignalHistoryStatus(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus Available { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus BudgetLimited { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus Unavailable { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus left, Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus left, Azure.Monitor.CloudHealth.EntityDiagnosisSignalHistoryStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosisSignalKind : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosisSignalKind(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind NestedHealthModel { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind Signal { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind UnresolvedSignal { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind left, Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind left, Azure.Monitor.CloudHealth.EntityDiagnosisSignalKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosticAggregationConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>
    {
        internal EntityDiagnosticAggregationConfiguration() { }
        public Azure.Monitor.CloudHealth.CloudHealthAggregationType AggregationType { get { throw null; } }
        public double? DegradedThreshold { get { throw null; } }
        public bool ShouldIgnoreUnknown { get { throw null; } }
        public double? UnhealthyThreshold { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthAggregationUnit? Unit { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityDiagnosticAggregationResolution : System.IEquatable<Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityDiagnosticAggregationResolution(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution Configured { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution Fallback { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution ImplicitDefault { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution left, Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution left, Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityDiagnosticEffectiveAggregation : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>
    {
        internal EntityDiagnosticEffectiveAggregation() { }
        public Azure.Monitor.CloudHealth.EntityDiagnosticAggregationConfiguration Configuration { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosticAggregationResolution Resolution { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosticHealthInput : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>
    {
        internal EntityDiagnosticHealthInput() { }
        public Azure.Monitor.CloudHealth.CloudHealthState EffectiveHealthState { get { throw null; } }
        public string Name { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosticSignalAggregationGroup : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>
    {
        internal EntityDiagnosticSignalAggregationGroup() { }
        public Azure.Monitor.CloudHealth.CloudHealthState AggregatedHealthState { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation EffectiveAggregation { get { throw null; } }
        public System.Collections.Generic.IList<string> Members { get { throw null; } }
        public string Name { get { throw null; } }
        public System.Collections.Generic.IList<string> UnresolvedMembers { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityDiagnosticSnapshot : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>
    {
        internal EntityDiagnosticSnapshot() { }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput> DependencyInputs { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityDiagnosticEffectiveAggregation EffectiveDependencyAggregation { get { throw null; } }
        public string EntityName { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityImpact Impact { get { throw null; } }
        public System.DateTimeOffset? LastHealthTransitionOn { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityTransitionReason? LastHealthTransitionReason { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosticSignalAggregationGroup> SignalAggregationGroups { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityDiagnosticHealthInput> SignalInputs { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot (Azure.Response response) { throw null; }
        protected virtual Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityDiagnosticSnapshot>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityHealthAnalysisQueryResult : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>
    {
        internal EntityHealthAnalysisQueryResult() { }
        public System.Collections.Generic.IList<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult> Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult (Azure.Response response) { throw null; }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisQueryResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityHealthAnalysisResult : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>
    {
        internal EntityHealthAnalysisResult() { }
        public System.DateTimeOffset EndsOn { get { throw null; } }
        public System.TimeSpan Lookback { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis Objective { get { throw null; } }
        public System.DateTimeOffset StartsOn { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityHealthStateDurations StateDurations { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthAnalysisResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthAnalysisResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityHealthAnalysisResult System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityHealthAnalysisResult System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthAnalysisResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityHealthObjectiveAnalysis : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>
    {
        internal EntityHealthObjectiveAnalysis() { }
        public System.TimeSpan ActualNonHealthyDuration { get { throw null; } }
        public double? ActualNonHealthyPercent { get { throw null; } }
        public System.TimeSpan? AllowedNonHealthyDuration { get { throw null; } }
        public double? AllowedNonHealthyPercent { get { throw null; } }
        public Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus EvaluationStatus { get { throw null; } }
        public System.TimeSpan? ExceededNonHealthyDuration { get { throw null; } }
        public double? ExceededNonHealthyPercent { get { throw null; } }
        public float? HealthObjective { get { throw null; } }
        public bool? IsMet { get { throw null; } }
        public System.DateTimeOffset ObjectiveResolvedOn { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthObjectiveAnalysis>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityHealthObjectiveEvaluationStatus : System.IEquatable<Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityHealthObjectiveEvaluationStatus(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus Complete { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus InsufficientCoverage { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus NotConfigured { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus left, Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus left, Azure.Monitor.CloudHealth.EntityHealthObjectiveEvaluationStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EntityHealthStateDurations : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>
    {
        internal EntityHealthStateDurations() { }
        public System.TimeSpan Degraded { get { throw null; } }
        public System.TimeSpan Healthy { get { throw null; } }
        public System.TimeSpan Unhealthy { get { throw null; } }
        public System.TimeSpan Unknown { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthStateDurations JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthStateDurations PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityHealthStateDurations System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityHealthStateDurations System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStateDurations>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityHealthStatePeriod : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>
    {
        internal EntityHealthStatePeriod() { }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthStatePeriod JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.EntityHealthStatePeriod PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.EntityHealthStatePeriod System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.EntityHealthStatePeriod System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.EntityHealthStatePeriod>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityImpact : System.IEquatable<Azure.Monitor.CloudHealth.EntityImpact>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityImpact(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityImpact Limited { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityImpact Standard { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityImpact Suppressed { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityImpact other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityImpact left, Azure.Monitor.CloudHealth.EntityImpact right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityImpact (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityImpact? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityImpact left, Azure.Monitor.CloudHealth.EntityImpact right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EntityTransitionReason : System.IEquatable<Azure.Monitor.CloudHealth.EntityTransitionReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EntityTransitionReason(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason ChildEntityDeletion { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason ChildEntityTransition { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason DependencyConfigChanged { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason SignalAggregationConfigChanged { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason SignalDeletion { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason SignalExpiration { get { throw null; } }
        public static Azure.Monitor.CloudHealth.EntityTransitionReason SignalTransition { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.EntityTransitionReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.EntityTransitionReason left, Azure.Monitor.CloudHealth.EntityTransitionReason right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityTransitionReason (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.EntityTransitionReason? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.EntityTransitionReason left, Azure.Monitor.CloudHealth.EntityTransitionReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class HealthModelStatus : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthModelStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthModelStatus>
    {
        internal HealthModelStatus() { }
        public bool HasHealthModel { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState? HealthModelState { get { throw null; } }
        public string RootEntityName { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.HealthModelStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Monitor.CloudHealth.HealthModelStatus (Azure.Response response) { throw null; }
        protected virtual Azure.Monitor.CloudHealth.HealthModelStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.HealthModelStatus System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthModelStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthModelStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.HealthModelStatus System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthModelStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthModelStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthModelStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HealthReport : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReport>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReport>
    {
        public HealthReport(string signalName, Azure.Monitor.CloudHealth.CloudHealthState healthState) { }
        public string AdditionalContext { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public Azure.Monitor.CloudHealth.HealthReportEvaluationRule EvaluationRules { get { throw null; } set { } }
        public int? ExpiresInMinutes { get { throw null; } set { } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public string SignalName { get { throw null; } }
        public double? Value { get { throw null; } set { } }
        protected virtual Azure.Monitor.CloudHealth.HealthReport JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Monitor.CloudHealth.HealthReport healthReport) { throw null; }
        protected virtual Azure.Monitor.CloudHealth.HealthReport PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.HealthReport System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReport>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReport>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.HealthReport System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReport>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReport>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReport>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HealthReportEvaluationRule : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>
    {
        public HealthReportEvaluationRule(Azure.Monitor.CloudHealth.HealthReportThresholdRule unhealthyRule) { }
        public Azure.Monitor.CloudHealth.HealthReportThresholdRule DegradedRule { get { throw null; } set { } }
        public Azure.Monitor.CloudHealth.HealthReportThresholdRule UnhealthyRule { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.HealthReportEvaluationRule JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.HealthReportEvaluationRule PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.HealthReportEvaluationRule System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.HealthReportEvaluationRule System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportEvaluationRule>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HealthReportThresholdRule : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>
    {
        public HealthReportThresholdRule(Azure.Monitor.CloudHealth.SignalOperator @operator) { }
        public Azure.Monitor.CloudHealth.SignalOperator Operator { get { throw null; } }
        public double? Threshold { get { throw null; } set { } }
        protected virtual Azure.Monitor.CloudHealth.HealthReportThresholdRule JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.HealthReportThresholdRule PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.HealthReportThresholdRule System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.HealthReportThresholdRule System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthReportThresholdRule>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HealthStateTransition : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthStateTransition>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthStateTransition>
    {
        internal HealthStateTransition() { }
        public Azure.Monitor.CloudHealth.CloudHealthState NewState { get { throw null; } }
        public System.DateTimeOffset OccurredOn { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState PreviousState { get { throw null; } }
        public string Reason { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.HealthStateTransition JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.HealthStateTransition PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.HealthStateTransition System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthStateTransition>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.HealthStateTransition>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.HealthStateTransition System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthStateTransition>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthStateTransition>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.HealthStateTransition>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class IngestHealthReportResult : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>
    {
        internal IngestHealthReportResult() { }
        public bool IsAccepted { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.IngestHealthReportResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Monitor.CloudHealth.IngestHealthReportResult (Azure.Response response) { throw null; }
        protected virtual Azure.Monitor.CloudHealth.IngestHealthReportResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.IngestHealthReportResult System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.IngestHealthReportResult System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.IngestHealthReportResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SignalHistoryDataPoint : System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>, System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>
    {
        internal SignalHistoryDataPoint() { }
        public string AdditionalContext { get { throw null; } }
        public Azure.Monitor.CloudHealth.CloudHealthState HealthState { get { throw null; } }
        public System.DateTimeOffset OccurredOn { get { throw null; } }
        public double? Value { get { throw null; } }
        protected virtual Azure.Monitor.CloudHealth.SignalHistoryDataPoint JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Monitor.CloudHealth.SignalHistoryDataPoint PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Monitor.CloudHealth.SignalHistoryDataPoint System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Monitor.CloudHealth.SignalHistoryDataPoint System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Monitor.CloudHealth.SignalHistoryDataPoint>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SignalOperator : System.IEquatable<Azure.Monitor.CloudHealth.SignalOperator>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SignalOperator(string value) { throw null; }
        public static Azure.Monitor.CloudHealth.SignalOperator Dynamic { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator Equal { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator GreaterThan { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator GreaterThanOrEqual { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator LessThan { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator LessThanOrEqual { get { throw null; } }
        public static Azure.Monitor.CloudHealth.SignalOperator NotEqual { get { throw null; } }
        public bool Equals(Azure.Monitor.CloudHealth.SignalOperator other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Monitor.CloudHealth.SignalOperator left, Azure.Monitor.CloudHealth.SignalOperator right) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.SignalOperator (string value) { throw null; }
        public static implicit operator Azure.Monitor.CloudHealth.SignalOperator? (string value) { throw null; }
        public static bool operator !=(Azure.Monitor.CloudHealth.SignalOperator left, Azure.Monitor.CloudHealth.SignalOperator right) { throw null; }
        public override string ToString() { throw null; }
    }
}

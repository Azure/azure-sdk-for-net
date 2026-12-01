```c#
namespace Azure.AI.Projects {
    public class AgentDataGenerationJobSource : DataGenerationJobSource, IJsonModel<AgentDataGenerationJobSource>, IPersistableModel<AgentDataGenerationJobSource> {
        public AgentDataGenerationJobSource(string agentName);
        public string AgentName { get; set; }
        public string AgentVersion { get; set; }
        public override string Description { get; set; }
        protected override DataGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentDataGenerationJobSource IJsonModel<AgentDataGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentDataGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentDataGenerationJobSource IPersistableModel<AgentDataGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentDataGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentDataGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class AgentEvaluatorGenerationJobSource : EvaluatorGenerationJobSource, IJsonModel<AgentEvaluatorGenerationJobSource>, IPersistableModel<AgentEvaluatorGenerationJobSource> {
        public AgentEvaluatorGenerationJobSource(string agentName);
        public string AgentName { get; set; }
        public string AgentVersion { get; set; }
        public string Description { get; set; }
        protected override EvaluatorGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentEvaluatorGenerationJobSource IJsonModel<AgentEvaluatorGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentEvaluatorGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentEvaluatorGenerationJobSource IPersistableModel<AgentEvaluatorGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentEvaluatorGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentEvaluatorGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class AgenticIdentityPreviewCredentials : AIProjectConnectionBaseCredential, IJsonModel<AgenticIdentityPreviewCredentials>, IPersistableModel<AgenticIdentityPreviewCredentials> {
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgenticIdentityPreviewCredentials IJsonModel<AgenticIdentityPreviewCredentials>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgenticIdentityPreviewCredentials>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgenticIdentityPreviewCredentials IPersistableModel<AgenticIdentityPreviewCredentials>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgenticIdentityPreviewCredentials>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgenticIdentityPreviewCredentials>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsight : IJsonModel<AgentInsight>, IPersistableModel<AgentInsight> {
        public string AgentName { get; }
        public string AgentVersion { get; }
        public string Category { get; }
        public DateTimeOffset CreatedOn { get; }
        public string Description { get; }
        public AgentInsightDetails Details { get; }
        public string Id { get; }
        public string MonitorId { get; }
        public AgentInsightSeverity Severity { get; }
        public AgentInsightStatus Status { get; }
        public string Title { get; }
        public int TraceCount { get; }
        public DateTimeOffset UpdatedOn { get; }
        public static explicit operator AgentInsight(ClientResult result);
        protected virtual AgentInsight JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsight PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsight IJsonModel<AgentInsight>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsight>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsight IPersistableModel<AgentInsight>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsight>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsight>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightDetails : IJsonModel<AgentInsightDetails>, IPersistableModel<AgentInsightDetails> {
        public IList<AgentInsightHighlightedTrace> HighlightedTraces { get; }
        public IList<AgentInsightLinkedTrace> LinkedTraces { get; }
        public AgentInsightRecommendedAction RecommendedActions { get; }
        protected virtual AgentInsightDetails JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightDetails PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightDetails IJsonModel<AgentInsightDetails>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightDetails>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightDetails IPersistableModel<AgentInsightDetails>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightDetails>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightDetails>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightEstimatedCost : IJsonModel<AgentInsightEstimatedCost>, IPersistableModel<AgentInsightEstimatedCost> {
        public double Amount { get; }
        public string Currency { get; }
        protected virtual AgentInsightEstimatedCost JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightEstimatedCost PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightEstimatedCost IJsonModel<AgentInsightEstimatedCost>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightEstimatedCost>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightEstimatedCost IPersistableModel<AgentInsightEstimatedCost>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightEstimatedCost>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightEstimatedCost>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightHighlightedTrace : IJsonModel<AgentInsightHighlightedTrace>, IPersistableModel<AgentInsightHighlightedTrace> {
        public TimeSpan DurationMs { get; }
        public string Summary { get; }
        public DateTimeOffset Timestamp { get; }
        public int? TotalTokens { get; }
        public string TraceId { get; }
        protected virtual AgentInsightHighlightedTrace JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightHighlightedTrace PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightHighlightedTrace IJsonModel<AgentInsightHighlightedTrace>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightHighlightedTrace>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightHighlightedTrace IPersistableModel<AgentInsightHighlightedTrace>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightHighlightedTrace>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightHighlightedTrace>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightLinkedTrace : IJsonModel<AgentInsightLinkedTrace>, IPersistableModel<AgentInsightLinkedTrace> {
        public DateTimeOffset Timestamp { get; }
        public string TraceId { get; }
        protected virtual AgentInsightLinkedTrace JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightLinkedTrace PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightLinkedTrace IJsonModel<AgentInsightLinkedTrace>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightLinkedTrace>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightLinkedTrace IPersistableModel<AgentInsightLinkedTrace>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightLinkedTrace>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightLinkedTrace>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightMonitor : IJsonModel<AgentInsightMonitor>, IPersistableModel<AgentInsightMonitor> {
        public string AgentName { get; }
        public bool Enabled { get; }
        public AgentInsightEstimatedCost EstimatedCost { get; }
        public string Id { get; }
        public string ModelDeploymentName { get; }
        public DateTimeOffset? NextScheduledRunOn { get; }
        public AgentInsightsOverview Overview { get; }
        public double RunIntervalHours { get; }
        public AgentInsightSuspension Suspension { get; }
        public DateTimeOffset UpdatedOn { get; }
        public static explicit operator AgentInsightMonitor(ClientResult result);
        protected virtual AgentInsightMonitor JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightMonitor PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightMonitor IJsonModel<AgentInsightMonitor>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightMonitor>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightMonitor IPersistableModel<AgentInsightMonitor>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightMonitor>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightMonitor>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightMonitorCreate : IJsonModel<AgentInsightMonitorCreate>, IPersistableModel<AgentInsightMonitorCreate> {
        public AgentInsightMonitorCreate(string agentName, string modelDeploymentName);
        public string AgentName { get; }
        public bool? Enabled { get; set; }
        public string ModelDeploymentName { get; }
        public double? RunIntervalHours { get; set; }
        public static implicit operator BinaryContent(AgentInsightMonitorCreate agentInsightMonitorCreate);
        protected virtual AgentInsightMonitorCreate JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightMonitorCreate PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightMonitorCreate IJsonModel<AgentInsightMonitorCreate>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightMonitorCreate>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightMonitorCreate IPersistableModel<AgentInsightMonitorCreate>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightMonitorCreate>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightMonitorCreate>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightMonitorListItem : IJsonModel<AgentInsightMonitorListItem>, IPersistableModel<AgentInsightMonitorListItem> {
        public string AgentName { get; }
        public bool Enabled { get; }
        public AgentInsightEstimatedCost EstimatedCost { get; }
        public string Id { get; }
        public string ModelDeploymentName { get; }
        public DateTimeOffset? NextScheduledRunOn { get; }
        public double RunIntervalHours { get; }
        public AgentInsightSuspension Suspension { get; }
        public DateTimeOffset UpdatedOn { get; }
        protected virtual AgentInsightMonitorListItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightMonitorListItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightMonitorListItem IJsonModel<AgentInsightMonitorListItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightMonitorListItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightMonitorListItem IPersistableModel<AgentInsightMonitorListItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightMonitorListItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightMonitorListItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightMonitors {
        protected AgentInsightMonitors();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CancelRun(string monitorId, string runId, RequestOptions options);
        public virtual ClientResult<AgentInsightRun> CancelRun(string monitorId, string runId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CancelRunAsync(string monitorId, string runId, RequestOptions options);
        public virtual Task<ClientResult<AgentInsightRun>> CancelRunAsync(string monitorId, string runId, CancellationToken cancellationToken = default);
        public virtual ClientResult Create(BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<AgentInsightMonitor> Create(AgentInsightMonitorCreate monitor, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateAsync(BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<AgentInsightMonitor>> CreateAsync(AgentInsightMonitorCreate monitor, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual OperationResult CreateRun(bool waitUntilCompleted, string monitorId, BinaryContent content, string operationId = null, RequestOptions options = null);
        [Experimental("SCME0006")]
        public virtual OperationResult CreateRun(bool waitUntilCompleted, string monitorId, AgentInsightRunCreate run, string operationId = null, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> CreateRunAsync(bool waitUntilCompleted, string monitorId, BinaryContent content, string operationId = null, RequestOptions options = null);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> CreateRunAsync(bool waitUntilCompleted, string monitorId, AgentInsightRunCreate run, string operationId = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string monitorId, RequestOptions options);
        public virtual ClientResult Delete(string monitorId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string monitorId, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string monitorId, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string monitorId, RequestOptions options);
        public virtual ClientResult<AgentInsightMonitor> Get(string monitorId, CancellationToken cancellationToken = default);
        public virtual CollectionResult<AgentInsightMonitorListItem> GetAll(string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, string agentName = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<AgentInsightMonitorListItem> GetAllAsync(string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, string agentName = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string monitorId, RequestOptions options);
        public virtual Task<ClientResult<AgentInsightMonitor>> GetAsync(string monitorId, CancellationToken cancellationToken = default);
        public virtual ClientResult GetInsight(string monitorId, string insightId, bool? includeDetails, RequestOptions options);
        public virtual ClientResult<AgentInsight> GetInsight(string monitorId, string insightId, bool? includeDetails = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetInsightAsync(string monitorId, string insightId, bool? includeDetails, RequestOptions options);
        public virtual Task<ClientResult<AgentInsight>> GetInsightAsync(string monitorId, string insightId, bool? includeDetails = null, CancellationToken cancellationToken = default);
        public virtual CollectionResult<AgentInsight> GetInsights(string monitorId, string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, string category = null, AgentInsightSeverity? severity = null, AgentInsightStatus? status = null, bool? includeDetails = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<AgentInsight> GetInsightsAsync(string monitorId, string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, string category = null, AgentInsightSeverity? severity = null, AgentInsightStatus? status = null, bool? includeDetails = null, CancellationToken cancellationToken = default);
        public virtual ClientResult GetRun(string monitorId, string runId, RequestOptions options);
        public virtual ClientResult<AgentInsightRun> GetRun(string monitorId, string runId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetRunAsync(string monitorId, string runId, RequestOptions options);
        public virtual Task<ClientResult<AgentInsightRun>> GetRunAsync(string monitorId, string runId, CancellationToken cancellationToken = default);
        public virtual CollectionResult<AgentInsightRun> GetRuns(string monitorId, string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, ProjectsJobStatus? status = null, AgentInsightRunTrigger? trigger = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<AgentInsightRun> GetRunsAsync(string monitorId, string after = null, string before = null, int? limit = null, MemoryStoreListOrder? order = null, ProjectsJobStatus? status = null, AgentInsightRunTrigger? trigger = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Reset(string monitorId, RequestOptions options);
        public virtual ClientResult Reset(string monitorId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> ResetAsync(string monitorId, RequestOptions options);
        public virtual Task<ClientResult> ResetAsync(string monitorId, CancellationToken cancellationToken = default);
        public virtual ClientResult Update(string monitorId, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult> UpdateAsync(string monitorId, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult UpdateInsight(string monitorId, string insightId, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult> UpdateInsightAsync(string monitorId, string insightId, BinaryContent content, RequestOptions options = null);
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightOverviewSource : IEquatable<AgentInsightOverviewSource> {
        public AgentInsightOverviewSource(string value);
        public static AgentInsightOverviewSource Generated { get; }
        public static AgentInsightOverviewSource UserOverride { get; }
        public static bool operator ==(AgentInsightOverviewSource left, AgentInsightOverviewSource right);
        public static implicit operator AgentInsightOverviewSource(string value);
        public static implicit operator AgentInsightOverviewSource?(string value);
        public static bool operator !=(AgentInsightOverviewSource left, AgentInsightOverviewSource right);
        public bool Equals(AgentInsightOverviewSource other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightPromptSurface : IEquatable<AgentInsightPromptSurface> {
        public AgentInsightPromptSurface(string value);
        public static AgentInsightPromptSurface Instructions { get; }
        public static AgentInsightPromptSurface Tool { get; }
        public static bool operator ==(AgentInsightPromptSurface left, AgentInsightPromptSurface right);
        public static implicit operator AgentInsightPromptSurface(string value);
        public static implicit operator AgentInsightPromptSurface?(string value);
        public static bool operator !=(AgentInsightPromptSurface left, AgentInsightPromptSurface right);
        public bool Equals(AgentInsightPromptSurface other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class AgentInsightProposedFix : IJsonModel<AgentInsightProposedFix>, IPersistableModel<AgentInsightProposedFix> {
        public IList<AgentInsightProposedFixChange> Changes { get; }
        public AgentInsightProposedFixKind Kind { get; }
        public string Text { get; }
        protected virtual AgentInsightProposedFix JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightProposedFix PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightProposedFix IJsonModel<AgentInsightProposedFix>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightProposedFix>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightProposedFix IPersistableModel<AgentInsightProposedFix>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightProposedFix>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightProposedFix>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightProposedFixChange : IJsonModel<AgentInsightProposedFixChange>, IPersistableModel<AgentInsightProposedFixChange> {
        public string Diff { get; }
        public string Language { get; }
        public BinaryData NewValue { get; }
        public BinaryData OldValue { get; }
        public string Path { get; }
        public AgentInsightPromptSurface? Surface { get; }
        public string Target { get; }
        protected virtual AgentInsightProposedFixChange JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightProposedFixChange PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightProposedFixChange IJsonModel<AgentInsightProposedFixChange>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightProposedFixChange>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightProposedFixChange IPersistableModel<AgentInsightProposedFixChange>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightProposedFixChange>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightProposedFixChange>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightProposedFixKind : IEquatable<AgentInsightProposedFixKind> {
        public AgentInsightProposedFixKind(string value);
        public static AgentInsightProposedFixKind CodeChange { get; }
        public static AgentInsightProposedFixKind PromptChange { get; }
        public static AgentInsightProposedFixKind Prose { get; }
        public static bool operator ==(AgentInsightProposedFixKind left, AgentInsightProposedFixKind right);
        public static implicit operator AgentInsightProposedFixKind(string value);
        public static implicit operator AgentInsightProposedFixKind?(string value);
        public static bool operator !=(AgentInsightProposedFixKind left, AgentInsightProposedFixKind right);
        public bool Equals(AgentInsightProposedFixKind other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class AgentInsightRecommendedAction : IJsonModel<AgentInsightRecommendedAction>, IPersistableModel<AgentInsightRecommendedAction> {
        public AgentInsightProposedFix ProposedFix { get; }
        protected virtual AgentInsightRecommendedAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightRecommendedAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightRecommendedAction IJsonModel<AgentInsightRecommendedAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightRecommendedAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightRecommendedAction IPersistableModel<AgentInsightRecommendedAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightRecommendedAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightRecommendedAction>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightRun : IJsonModel<AgentInsightRun>, IPersistableModel<AgentInsightRun> {
        public string AgentName { get; }
        public DateTimeOffset? CompletedOn { get; }
        public DateTimeOffset CreatedOn { get; }
        public string Id { get; }
        public AgentInsightRunCreate Inputs { get; }
        public string ModelDeploymentName { get; }
        public string MonitorId { get; }
        public AgentInsightRunResult Result { get; }
        public DateTimeOffset? StartedOn { get; }
        public ProjectsJobStatus Status { get; }
        public AgentInsightRunTrigger Trigger { get; }
        public DateTimeOffset UpdatedOn { get; }
        public DateTimeOffset WindowEnd { get; }
        public DateTimeOffset WindowStart { get; }
        public static explicit operator AgentInsightRun(ClientResult result);
        protected virtual AgentInsightRun JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightRun PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightRun IJsonModel<AgentInsightRun>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightRun>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightRun IPersistableModel<AgentInsightRun>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightRun>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightRun>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightRunCreate : IJsonModel<AgentInsightRunCreate>, IPersistableModel<AgentInsightRunCreate> {
        public AgentInsightRunCreate();
        public double? LookbackHours { get; set; }
        public static implicit operator BinaryContent(AgentInsightRunCreate agentInsightRunCreate);
        protected virtual AgentInsightRunCreate JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightRunCreate PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightRunCreate IJsonModel<AgentInsightRunCreate>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightRunCreate>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightRunCreate IPersistableModel<AgentInsightRunCreate>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightRunCreate>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightRunCreate>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightRunResult : IJsonModel<AgentInsightRunResult>, IPersistableModel<AgentInsightRunResult> {
        public int InsightsCreated { get; }
        public int InsightsReopened { get; }
        public int InsightsUpdated { get; }
        public AgentInsightTokenUsage TokenUsage { get; }
        public int TracesAnalyzed { get; }
        public int TracesInWindow { get; }
        public static explicit operator AgentInsightRunResult(ClientResult result);
        protected virtual AgentInsightRunResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightRunResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightRunResult IJsonModel<AgentInsightRunResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightRunResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightRunResult IPersistableModel<AgentInsightRunResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightRunResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightRunResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightRunTrigger : IEquatable<AgentInsightRunTrigger> {
        public AgentInsightRunTrigger(string value);
        public static AgentInsightRunTrigger OnDemand { get; }
        public static AgentInsightRunTrigger Scheduled { get; }
        public static bool operator ==(AgentInsightRunTrigger left, AgentInsightRunTrigger right);
        public static implicit operator AgentInsightRunTrigger(string value);
        public static implicit operator AgentInsightRunTrigger?(string value);
        public static bool operator !=(AgentInsightRunTrigger left, AgentInsightRunTrigger right);
        public bool Equals(AgentInsightRunTrigger other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightSeverity : IEquatable<AgentInsightSeverity> {
        public AgentInsightSeverity(string value);
        public static AgentInsightSeverity High { get; }
        public static AgentInsightSeverity Low { get; }
        public static AgentInsightSeverity Medium { get; }
        public static bool operator ==(AgentInsightSeverity left, AgentInsightSeverity right);
        public static implicit operator AgentInsightSeverity(string value);
        public static implicit operator AgentInsightSeverity?(string value);
        public static bool operator !=(AgentInsightSeverity left, AgentInsightSeverity right);
        public bool Equals(AgentInsightSeverity other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class AgentInsightsOverview : IJsonModel<AgentInsightsOverview>, IPersistableModel<AgentInsightsOverview> {
        public string Content { get; }
        public AgentInsightOverviewSource Source { get; }
        public DateTimeOffset UpdatedOn { get; }
        protected virtual AgentInsightsOverview JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightsOverview PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightsOverview IJsonModel<AgentInsightsOverview>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightsOverview>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightsOverview IPersistableModel<AgentInsightsOverview>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightsOverview>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightsOverview>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct AgentInsightStatus : IEquatable<AgentInsightStatus> {
        public AgentInsightStatus(string value);
        public static AgentInsightStatus Active { get; }
        public static AgentInsightStatus Ignored { get; }
        public static AgentInsightStatus Resolved { get; }
        public static bool operator ==(AgentInsightStatus left, AgentInsightStatus right);
        public static implicit operator AgentInsightStatus(string value);
        public static implicit operator AgentInsightStatus?(string value);
        public static bool operator !=(AgentInsightStatus left, AgentInsightStatus right);
        public bool Equals(AgentInsightStatus other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class AgentInsightSuspension : IJsonModel<AgentInsightSuspension>, IPersistableModel<AgentInsightSuspension> {
        public string Code { get; }
        public IDictionary<string, BinaryData> Details { get; }
        public string Message { get; }
        public DateTimeOffset OccurredOn { get; }
        protected virtual AgentInsightSuspension JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightSuspension PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightSuspension IJsonModel<AgentInsightSuspension>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightSuspension>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightSuspension IPersistableModel<AgentInsightSuspension>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightSuspension>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightSuspension>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInsightTokenUsage : IJsonModel<AgentInsightTokenUsage>, IPersistableModel<AgentInsightTokenUsage> {
        public int? CachedTokens { get; }
        public int InputTokens { get; }
        public int OutputTokens { get; }
        public int TotalTokens { get; }
        protected virtual AgentInsightTokenUsage JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AgentInsightTokenUsage PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInsightTokenUsage IJsonModel<AgentInsightTokenUsage>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInsightTokenUsage>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInsightTokenUsage IPersistableModel<AgentInsightTokenUsage>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInsightTokenUsage>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInsightTokenUsage>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInvocationsApiDispatchPayload : RoutineDispatchPayload, IJsonModel<AgentInvocationsApiDispatchPayload>, IPersistableModel<AgentInvocationsApiDispatchPayload> {
        public AgentInvocationsApiDispatchPayload(BinaryData input);
        public BinaryData Input { get; }
        protected override RoutineDispatchPayload JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineDispatchPayload PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInvocationsApiDispatchPayload IJsonModel<AgentInvocationsApiDispatchPayload>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInvocationsApiDispatchPayload>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInvocationsApiDispatchPayload IPersistableModel<AgentInvocationsApiDispatchPayload>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInvocationsApiDispatchPayload>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInvocationsApiDispatchPayload>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentInvocationsApiRoutineAction : RoutineAction, IJsonModel<AgentInvocationsApiRoutineAction>, IPersistableModel<AgentInvocationsApiRoutineAction> {
        public AgentInvocationsApiRoutineAction();
        public string AgentEndpointId { get; set; }
        public string AgentName { get; set; }
        public BinaryData Input { get; set; }
        public string SessionId { get; set; }
        protected override RoutineAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentInvocationsApiRoutineAction IJsonModel<AgentInvocationsApiRoutineAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentInvocationsApiRoutineAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentInvocationsApiRoutineAction IPersistableModel<AgentInvocationsApiRoutineAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentInvocationsApiRoutineAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentInvocationsApiRoutineAction>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentResponsesApiDispatchPayload : RoutineDispatchPayload, IJsonModel<AgentResponsesApiDispatchPayload>, IPersistableModel<AgentResponsesApiDispatchPayload> {
        public AgentResponsesApiDispatchPayload(BinaryData input);
        public BinaryData Input { get; }
        protected override RoutineDispatchPayload JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineDispatchPayload PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentResponsesApiDispatchPayload IJsonModel<AgentResponsesApiDispatchPayload>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentResponsesApiDispatchPayload>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentResponsesApiDispatchPayload IPersistableModel<AgentResponsesApiDispatchPayload>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentResponsesApiDispatchPayload>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentResponsesApiDispatchPayload>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentResponsesApiRoutineAction : RoutineAction, IJsonModel<AgentResponsesApiRoutineAction>, IPersistableModel<AgentResponsesApiRoutineAction> {
        public AgentResponsesApiRoutineAction();
        public string AgentEndpointId { get; set; }
        public string AgentName { get; set; }
        public string Conversation { get; set; }
        public BinaryData Input { get; set; }
        protected override RoutineAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentResponsesApiRoutineAction IJsonModel<AgentResponsesApiRoutineAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentResponsesApiRoutineAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentResponsesApiRoutineAction IPersistableModel<AgentResponsesApiRoutineAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentResponsesApiRoutineAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentResponsesApiRoutineAction>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectBlobReference : IJsonModel<AIProjectBlobReference>, IPersistableModel<AIProjectBlobReference> {
        public Uri BlobUri { get; }
        public BlobReferenceSasCredential Credential { get; }
        public string StorageAccountArmId { get; }
        protected virtual AIProjectBlobReference JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectBlobReference PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectBlobReference IJsonModel<AIProjectBlobReference>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectBlobReference>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectBlobReference IPersistableModel<AIProjectBlobReference>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectBlobReference>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectBlobReference>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectClient : ClientConnectionProvider {
        [Experimental("SCME0002")]
        public AIProjectClient(AIProjectClientSettings settings);
        public AIProjectClient(Uri endpoint, AuthenticationTokenProvider tokenProvider);
        public AIProjectClient(Uri endpoint, AuthenticationTokenProvider tokenProvider, AIProjectClientOptions options);
        protected AIProjectClient();
        public virtual AgentAdministrationClient AgentAdministrationClient { get; }
        [Experimental("AAIP001")]
        public virtual AgentInsightMonitors AgentInsightMonitors { get; }
        public virtual AIProjectConnectionsOperations Connections { get; }
        public virtual DataGenerationJobs DataGenerationJobs { get; }
        public virtual AIProjectDatasetsOperations Datasets { get; }
        public virtual AIProjectDeploymentsOperations Deployments { get; }
        public virtual EvaluationRules EvaluationRules { get; }
        public virtual EvaluationTaxonomies EvaluationTaxonomies { get; }
        public virtual EvaluatorGenerationJobs EvaluatorGenerationJobs { get; }
        public virtual ProjectEvaluators Evaluators { get; }
        public virtual AIProjectIndexesOperations Indexes { get; }
        [Experimental("AAIP001")]
        public virtual ProjectInsights Insights { get; }
        [Experimental("AAIP001")]
        public virtual AIProjectMemoryStores MemoryStores { get; }
        [Experimental("AAIP001")]
        public virtual AIProjectModels Models { get; }
        public ClientPipeline Pipeline { get; }
        public virtual ProjectOpenAIClient ProjectOpenAIClient { get; }
        [Experimental("AAIP002")]
        public virtual ProjectsRealtimeClient ProjectsRealtimeClient { get; }
        [Experimental("AAIP001")]
        public virtual RedTeams RedTeams { get; }
        [Experimental("AAIP001")]
        public virtual AIProjectRoutines Routines { get; }
        [Experimental("AAIP001")]
        public virtual ProjectSchedules Schedules { get; }
        public virtual AIProjectTelemetry Telemetry { get; }
        [Experimental("AAIP001")]
        public virtual AIProjectMemoryStores GetAIProjectMemoryStoresClient();
        public override IEnumerable<ClientConnection> GetAllConnections();
        public override ClientConnection GetConnection(string connectionId);
    }

    public class AIProjectClientOptions : ClientPipelineOptions {
        public enum ServiceVersion {
            V2025_05_01 = 1,
            V1 = 2,
        }

        public AIProjectClientOptions(ServiceVersion version = V1);
        public string UserAgentApplicationId { get; set; }
    }

    [Experimental("SCME0002")]
    public class AIProjectClientSettings : ClientSettings {
        public AIProjectClientSettings();
        public Uri Endpoint { get; set; }
        public AIProjectClientOptions Options { get; set; }
        protected override void BindCore(IConfigurationSection section);
    }

    public class AIProjectConnection : IJsonModel<AIProjectConnection>, IPersistableModel<AIProjectConnection> {
        public AIProjectConnectionBaseCredential Credentials { get; }
        public string Id { get; }
        public bool IsDefault { get; }
        public IReadOnlyDictionary<string, string> Metadata { get; }
        public string Name { get; }
        public string Target { get; }
        public ConnectionType Type { get; }
        public static explicit operator AIProjectConnection(ClientResult result);
        protected virtual AIProjectConnection JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectConnection PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnection IJsonModel<AIProjectConnection>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnection>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnection IPersistableModel<AIProjectConnection>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnection>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnection>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectConnectionApiKeyCredential : AIProjectConnectionBaseCredential, IJsonModel<AIProjectConnectionApiKeyCredential>, IPersistableModel<AIProjectConnectionApiKeyCredential> {
        public string ApiKey { get; }
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnectionApiKeyCredential IJsonModel<AIProjectConnectionApiKeyCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnectionApiKeyCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnectionApiKeyCredential IPersistableModel<AIProjectConnectionApiKeyCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnectionApiKeyCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnectionApiKeyCredential>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownAIProjectConnectionBaseCredential))]
    public abstract class AIProjectConnectionBaseCredential : IJsonModel<AIProjectConnectionBaseCredential>, IPersistableModel<AIProjectConnectionBaseCredential> {
        protected virtual AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnectionBaseCredential IJsonModel<AIProjectConnectionBaseCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnectionBaseCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnectionBaseCredential IPersistableModel<AIProjectConnectionBaseCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnectionBaseCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnectionBaseCredential>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectConnectionCustomCredential : AIProjectConnectionBaseCredential, IJsonModel<AIProjectConnectionCustomCredential>, IPersistableModel<AIProjectConnectionCustomCredential> {
        public IReadOnlyDictionary<string, string> Keys { get; }
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnectionCustomCredential IJsonModel<AIProjectConnectionCustomCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnectionCustomCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnectionCustomCredential IPersistableModel<AIProjectConnectionCustomCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnectionCustomCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnectionCustomCredential>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectConnectionEntraIdCredential : AIProjectConnectionBaseCredential, IJsonModel<AIProjectConnectionEntraIdCredential>, IPersistableModel<AIProjectConnectionEntraIdCredential> {
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnectionEntraIdCredential IJsonModel<AIProjectConnectionEntraIdCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnectionEntraIdCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnectionEntraIdCredential IPersistableModel<AIProjectConnectionEntraIdCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnectionEntraIdCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnectionEntraIdCredential>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectConnectionSasCredential : AIProjectConnectionBaseCredential, IJsonModel<AIProjectConnectionSasCredential>, IPersistableModel<AIProjectConnectionSasCredential> {
        public string SasToken { get; }
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectConnectionSasCredential IJsonModel<AIProjectConnectionSasCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectConnectionSasCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectConnectionSasCredential IPersistableModel<AIProjectConnectionSasCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectConnectionSasCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectConnectionSasCredential>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectConnectionsOperations {
        protected AIProjectConnectionsOperations();
        public ClientPipeline Pipeline { get; }
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnection(string connectionName, bool includeCredentials, CancellationToken cancellationToken) instead.")]
        public virtual ClientResult<AIProjectConnection> GetConnection(string connectionName, bool includeCredentials, string clientRequestId, CancellationToken cancellationToken);
        public virtual ClientResult<AIProjectConnection> GetConnection(string connectionName, bool includeCredentials = false, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnectionAsync(string connectionName, bool includeCredentials, CancellationToken cancellationToken) instead.")]
        public virtual Task<ClientResult<AIProjectConnection>> GetConnectionAsync(string connectionName, bool includeCredentials, string clientRequestId, CancellationToken cancellationToken);
        public virtual Task<ClientResult<AIProjectConnection>> GetConnectionAsync(string connectionName, bool includeCredentials = false, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnections(string connectionType, bool? defaultConnection, RequestOptions options) instead.")]
        public virtual CollectionResult GetConnections(string connectionType, bool? defaultConnection, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnections(ConnectionType? connectionType, bool? defaultConnection, CancellationToken cancellationToken) instead.")]
        public virtual CollectionResult<AIProjectConnection> GetConnections(ConnectionType? connectionType, bool? defaultConnection, string clientRequestId, CancellationToken cancellationToken);
        public virtual CollectionResult GetConnections(string connectionType, bool? defaultConnection, RequestOptions options);
        public virtual CollectionResult<AIProjectConnection> GetConnections(ConnectionType? connectionType = null, bool? defaultConnection = null, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnectionsAsync(string connectionType, bool? defaultConnection, RequestOptions options) instead.")]
        public virtual AsyncCollectionResult GetConnectionsAsync(string connectionType, bool? defaultConnection, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetConnectionsAsync(ConnectionType? connectionType, bool? defaultConnection, CancellationToken cancellationToken) instead.")]
        public virtual AsyncCollectionResult<AIProjectConnection> GetConnectionsAsync(ConnectionType? connectionType, bool? defaultConnection, string clientRequestId, CancellationToken cancellationToken);
        public virtual AsyncCollectionResult GetConnectionsAsync(string connectionType, bool? defaultConnection, RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectConnection> GetConnectionsAsync(ConnectionType? connectionType = null, bool? defaultConnection = null, CancellationToken cancellationToken = default);
        public virtual AIProjectConnection GetDefaultConnection(ConnectionType? connectionType = null, bool includeCredentials = false);
        public virtual Task<AIProjectConnection> GetDefaultConnectionAsync(ConnectionType? connectionType = null, bool includeCredentials = false);
    }

    public class AIProjectCosmosDBIndex : AIProjectIndex, IJsonModel<AIProjectCosmosDBIndex>, IPersistableModel<AIProjectCosmosDBIndex> {
        public AIProjectCosmosDBIndex();
        public AIProjectCosmosDBIndex(string connectionName, string databaseName, string containerName, EmbeddingConfiguration embeddingConfiguration, AIProjectIndexFieldMapping fieldMapping);
        public string ConnectionName { get; set; }
        public string ContainerName { get; set; }
        public string DatabaseName { get; set; }
        public EmbeddingConfiguration EmbeddingConfiguration { get; set; }
        public AIProjectIndexFieldMapping FieldMapping { get; set; }
        protected override AIProjectIndex JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectIndex PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectCosmosDBIndex IJsonModel<AIProjectCosmosDBIndex>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectCosmosDBIndex>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectCosmosDBIndex IPersistableModel<AIProjectCosmosDBIndex>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectCosmosDBIndex>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectCosmosDBIndex>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownAIProjectDataset))]
    public abstract class AIProjectDataset : IJsonModel<AIProjectDataset>, IPersistableModel<AIProjectDataset> {
        public string ConnectionName { get; set; }
        public Uri DataUri { get; set; }
        public string Description { get; set; }
        public string Id { get; }
        public bool? IsReference { get; }
        public string Name { get; }
        public IDictionary<string, string> Tags { get; }
        public string Version { get; }
        public static explicit operator AIProjectDataset(ClientResult result);
        protected virtual AIProjectDataset JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectDataset PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectDataset IJsonModel<AIProjectDataset>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectDataset>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectDataset IPersistableModel<AIProjectDataset>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectDataset>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectDataset>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectDatasetsOperations {
        protected AIProjectDatasetsOperations();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateOrUpdate(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult> CreateOrUpdateAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult Delete(string name, string version, RequestOptions options);
        public virtual ClientResult Delete(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual ClientResult GetCredentials(string name, string version, RequestOptions options);
        public virtual ClientResult<DatasetCredential> GetCredentials(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetCredentialsAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult<DatasetCredential>> GetCredentialsAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual ClientResult GetDataset(string name, string version, RequestOptions options);
        public virtual ClientResult<AIProjectDataset> GetDataset(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetDatasetAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult<AIProjectDataset>> GetDatasetAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetDatasets(RequestOptions options);
        public virtual CollectionResult<AIProjectDataset> GetDatasets(CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetDatasetsAsync(RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectDataset> GetDatasetsAsync(CancellationToken cancellationToken = default);
        public virtual CollectionResult GetDatasetVersions(string name, RequestOptions options);
        public virtual CollectionResult<AIProjectDataset> GetDatasetVersions(string name, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetDatasetVersionsAsync(string name, RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectDataset> GetDatasetVersionsAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult PendingUpload(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<PendingUploadResult> PendingUpload(string name, string version, PendingUploadConfiguration configuration, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> PendingUploadAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<PendingUploadResult>> PendingUploadAsync(string name, string version, PendingUploadConfiguration configuration, CancellationToken cancellationToken = default);
        public virtual ClientResult<FileDataset> UploadFile(string name, string version, string filePath, string? connectionName = null);
        public virtual Task<ClientResult<FileDataset>> UploadFileAsync(string name, string version, string filePath, string? connectionName = null);
        public virtual ClientResult<FolderDataset> UploadFolder(string name, string version, string folderPath, string? connectionName = null, Regex? filePattern = null);
        public virtual Task<ClientResult<FolderDataset>> UploadFolderAsync(string name, string version, string folderPath, string? connectionName = null, Regex? filePattern = null);
    }

    [PersistableModelProxy(typeof(UnknownAIProjectDeployment))]
    public abstract class AIProjectDeployment : IJsonModel<AIProjectDeployment>, IPersistableModel<AIProjectDeployment> {
        public string Name { get; }
        public static explicit operator AIProjectDeployment(ClientResult result);
        protected virtual AIProjectDeployment JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectDeployment PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectDeployment IJsonModel<AIProjectDeployment>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectDeployment>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectDeployment IPersistableModel<AIProjectDeployment>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectDeployment>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectDeployment>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectDeploymentsOperations {
        protected AIProjectDeploymentsOperations();
        public ClientPipeline Pipeline { get; }
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeployment(string name, RequestOptions options) instead.")]
        public virtual ClientResult GetDeployment(string name, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentAsync(string name, CancellationToken cancellationToken) instead.")]
        public virtual ClientResult<AIProjectDeployment> GetDeployment(string name, string clientRequestId, CancellationToken cancellationToken);
        public virtual ClientResult GetDeployment(string name, RequestOptions options);
        public virtual ClientResult<AIProjectDeployment> GetDeployment(string name, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentAsync(string name, RequestOptions options) instead.")]
        public virtual Task<ClientResult> GetDeploymentAsync(string name, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentAsync(string name, CancellationToken cancellationToken) instead.")]
        public virtual Task<ClientResult<AIProjectDeployment>> GetDeploymentAsync(string name, string clientRequestId, CancellationToken cancellationToken);
        public virtual Task<ClientResult> GetDeploymentAsync(string name, RequestOptions options);
        public virtual Task<ClientResult<AIProjectDeployment>> GetDeploymentAsync(string name, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeployments(string modelPublisher, string modelName, string deploymentType, RequestOptions options) instead.")]
        public virtual CollectionResult GetDeployments(string modelPublisher, string modelName, string deploymentType, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentsAsync(string modelPublisher, string modelName, AIProjectDeploymentType? deploymentType, CancellationToken cancellationToken) instead.")]
        public virtual CollectionResult<AIProjectDeployment> GetDeployments(string modelPublisher, string modelName, AIProjectDeploymentType? deploymentType, string clientRequestId, CancellationToken cancellationToken);
        public virtual CollectionResult GetDeployments(string modelPublisher, string modelName, string deploymentType, RequestOptions options);
        public virtual CollectionResult<AIProjectDeployment> GetDeployments(string modelPublisher = null, string modelName = null, AIProjectDeploymentType? deploymentType = null, CancellationToken cancellationToken = default);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentsAsync(string modelPublisher, string modelName, string deploymentType, RequestOptions options) instead.")]
        public virtual AsyncCollectionResult GetDeploymentsAsync(string modelPublisher, string modelName, string deploymentType, string clientRequestId, RequestOptions options);
        [Obsolete("This method is obsolete as the clientRequestId parameter is not used. Please use GetDeploymentsAsync(string modelPublisher, string modelName, AIProjectDeploymentType? deploymentType, CancellationToken cancellationToken) instead.")]
        public virtual AsyncCollectionResult<AIProjectDeployment> GetDeploymentsAsync(string modelPublisher, string modelName, AIProjectDeploymentType? deploymentType, string clientRequestId, CancellationToken cancellationToken);
        public virtual AsyncCollectionResult GetDeploymentsAsync(string modelPublisher, string modelName, string deploymentType, RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectDeployment> GetDeploymentsAsync(string modelPublisher = null, string modelName = null, AIProjectDeploymentType? deploymentType = null, CancellationToken cancellationToken = default);
    }

    public readonly struct AIProjectDeploymentType : IEquatable<AIProjectDeploymentType> {
        public AIProjectDeploymentType(string value);
        public static AIProjectDeploymentType ModelDeployment { get; }
        public static bool operator ==(AIProjectDeploymentType left, AIProjectDeploymentType right);
        public static implicit operator AIProjectDeploymentType(string value);
        public static implicit operator AIProjectDeploymentType?(string value);
        public static bool operator !=(AIProjectDeploymentType left, AIProjectDeploymentType right);
        public bool Equals(AIProjectDeploymentType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [PersistableModelProxy(typeof(UnknownAIProjectIndex))]
    public abstract class AIProjectIndex : IJsonModel<AIProjectIndex>, IPersistableModel<AIProjectIndex> {
        public string Description { get; set; }
        public string Id { get; }
        public string Name { get; }
        public IDictionary<string, string> Tags { get; }
        public string Version { get; }
        public static explicit operator AIProjectIndex(ClientResult result);
        protected virtual AIProjectIndex JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectIndex PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectIndex IJsonModel<AIProjectIndex>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectIndex>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectIndex IPersistableModel<AIProjectIndex>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectIndex>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectIndex>.Write(ModelReaderWriterOptions options);
    }

    public class AIProjectIndexesOperations {
        protected AIProjectIndexesOperations();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult<AIProjectIndex> CreateOrUpdate(string name, string version, AIProjectIndex index, CancellationToken cancellationToken = default);
        public virtual ClientResult CreateOrUpdate(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<AIProjectIndex>> CreateOrUpdateAsync(string name, string version, AIProjectIndex index, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateOrUpdateAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult Delete(string name, string version, RequestOptions options);
        public virtual ClientResult Delete(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual ClientResult GetIndex(string name, string version, RequestOptions options);
        public virtual ClientResult<AIProjectIndex> GetIndex(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetIndexAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult<AIProjectIndex>> GetIndexAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetIndexes(RequestOptions options);
        public virtual CollectionResult<AIProjectIndex> GetIndexes(CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetIndexesAsync(RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectIndex> GetIndexesAsync(CancellationToken cancellationToken = default);
        public virtual CollectionResult GetIndexVersions(string name, RequestOptions options);
        public virtual CollectionResult<AIProjectIndex> GetIndexVersions(string name, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetIndexVersionsAsync(string name, RequestOptions options);
        public virtual AsyncCollectionResult<AIProjectIndex> GetIndexVersionsAsync(string name, CancellationToken cancellationToken = default);
    }

    public class AIProjectIndexFieldMapping : IJsonModel<AIProjectIndexFieldMapping>, IPersistableModel<AIProjectIndexFieldMapping> {
        public AIProjectIndexFieldMapping(IEnumerable<string> contentFields);
        public IList<string> ContentFields { get; }
        public string FilepathField { get; set; }
        public IList<string> MetadataFields { get; }
        public string TitleField { get; set; }
        public string UrlField { get; set; }
        public IList<string> VectorFields { get; }
        protected virtual AIProjectIndexFieldMapping JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual AIProjectIndexFieldMapping PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AIProjectIndexFieldMapping IJsonModel<AIProjectIndexFieldMapping>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AIProjectIndexFieldMapping>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AIProjectIndexFieldMapping IPersistableModel<AIProjectIndexFieldMapping>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AIProjectIndexFieldMapping>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AIProjectIndexFieldMapping>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AIProjectModels {
        protected AIProjectModels();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateModelVersionRequest(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<CreateAsyncResult> CreateModelVersionRequest(string name, string version, ModelVersion modelVersion, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateModelVersionRequestAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<CreateAsyncResult>> CreateModelVersionRequestAsync(string name, string version, ModelVersion modelVersion, CancellationToken cancellationToken = default);
        public virtual ClientResult DeleteModelVersion(string name, string version, RequestOptions options);
        public virtual ClientResult DeleteModelVersion(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteModelVersionAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult> DeleteModelVersionAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetLatestModelVersions(RequestOptions options);
        public virtual CollectionResult<ModelVersion> GetLatestModelVersions(CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetLatestModelVersionsAsync(RequestOptions options);
        public virtual AsyncCollectionResult<ModelVersion> GetLatestModelVersionsAsync(CancellationToken cancellationToken = default);
        public virtual ClientResult GetModelCredentials(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<DatasetCredential> GetModelCredentials(string name, string version, ModelCredentialContent credentialRequest, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetModelCredentialsAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<DatasetCredential>> GetModelCredentialsAsync(string name, string version, ModelCredentialContent credentialRequest, CancellationToken cancellationToken = default);
        public virtual ClientResult GetModelVersion(string name, string version, RequestOptions options);
        public virtual ClientResult<ModelVersion> GetModelVersion(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetModelVersionAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult<ModelVersion>> GetModelVersionAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetModelVersions(string name, RequestOptions options);
        public virtual CollectionResult<ModelVersion> GetModelVersions(string name, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetModelVersionsAsync(string name, RequestOptions options);
        public virtual AsyncCollectionResult<ModelVersion> GetModelVersionsAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult StartModelPendingUpload(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<ModelPendingUploadResult> StartModelPendingUpload(string name, string version, ModelPendingUploadContent pendingUploadRequest, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> StartModelPendingUploadAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<ModelPendingUploadResult>> StartModelPendingUploadAsync(string name, string version, ModelPendingUploadContent pendingUploadRequest, CancellationToken cancellationToken = default);
        public virtual ClientResult<ModelVersion> UpdateModelVersion(string name, string version, UpdateModelVersionOptions updateOptions, CancellationToken cancellationToken = default);
        public virtual ClientResult UpdateModelVersion(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<ModelVersion>> UpdateModelVersionAsync(string name, string version, UpdateModelVersionOptions updateOptions, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> UpdateModelVersionAsync(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Uri UploadModel(string path, string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<Uri> UploadModelAsync(string path, string name, string version, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP001")]
    public class AIProjectRoutines {
        protected AIProjectRoutines();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult<ProjectsRoutine> CreateOrUpdate(string name, ProjectsRoutineOptions options, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<ProjectsRoutine>> CreateOrUpdateAsync(string name, ProjectsRoutineOptions options, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult<ProjectsRoutine> Disable(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<ProjectsRoutine>> DisableAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult<DispatchRoutineResult> Dispatch(string name, RoutineDispatchPayload payload = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<DispatchRoutineResult>> DispatchAsync(string name, RoutineDispatchPayload payload = null, CancellationToken cancellationToken = default);
        public virtual ClientResult<ProjectsRoutine> Enable(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<ProjectsRoutine>> EnableAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult<ProjectsRoutine> Get(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<ProjectsRoutine>> GetAsync(string name, CancellationToken cancellationToken = default);
        public virtual CollectionResult<RoutineRun> GetRoutineRuns(string routineName, string filter = null, int? limit = null, string after = null, MemoryStoreListOrder? order = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<RoutineRun> GetRoutineRunsAsync(string routineName, string filter = null, int? limit = null, string after = null, MemoryStoreListOrder? order = null, CancellationToken cancellationToken = default);
        public virtual CollectionResult<ProjectsRoutine> GetRoutines(int? limit = null, string after = null, MemoryStoreListOrder? order = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<ProjectsRoutine> GetRoutinesAsync(int? limit = null, string after = null, MemoryStoreListOrder? order = null, CancellationToken cancellationToken = default);
    }

    public class AIProjectTelemetry {
        public AIProjectTelemetry(AIProjectClient outerInstance);
        public string GetApplicationInsightsConnectionString();
        public Task<string> GetApplicationInsightsConnectionStringAsync();
    }

    [Experimental("AAIP001")]
    public class ArtifactProfile : IJsonModel<ArtifactProfile>, IPersistableModel<ArtifactProfile> {
        public FoundryModelArtifactProfileCategory Category { get; }
        public IList<FoundryModelArtifactProfileSignal> Signals { get; }
        protected virtual ArtifactProfile JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ArtifactProfile PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ArtifactProfile IJsonModel<ArtifactProfile>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ArtifactProfile>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ArtifactProfile IPersistableModel<ArtifactProfile>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ArtifactProfile>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ArtifactProfile>.Write(ModelReaderWriterOptions options);
    }

    [ModelReaderWriterBuildable(typeof(AgentClusterInsightRequest))]
    [ModelReaderWriterBuildable(typeof(AgentClusterInsightResult))]
    [ModelReaderWriterBuildable(typeof(AgentDataGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(AgentEvaluatorGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(AgenticIdentityPreviewCredentials))]
    [ModelReaderWriterBuildable(typeof(AgentInsight))]
    [ModelReaderWriterBuildable(typeof(AgentInsightDetails))]
    [ModelReaderWriterBuildable(typeof(AgentInsightEstimatedCost))]
    [ModelReaderWriterBuildable(typeof(AgentInsightHighlightedTrace))]
    [ModelReaderWriterBuildable(typeof(AgentInsightLinkedTrace))]
    [ModelReaderWriterBuildable(typeof(AgentInsightMonitor))]
    [ModelReaderWriterBuildable(typeof(AgentInsightMonitorCreate))]
    [ModelReaderWriterBuildable(typeof(AgentInsightMonitorListItem))]
    [ModelReaderWriterBuildable(typeof(AgentInsightProposedFix))]
    [ModelReaderWriterBuildable(typeof(AgentInsightProposedFixChange))]
    [ModelReaderWriterBuildable(typeof(AgentInsightRecommendedAction))]
    [ModelReaderWriterBuildable(typeof(AgentInsightRun))]
    [ModelReaderWriterBuildable(typeof(AgentInsightRunCreate))]
    [ModelReaderWriterBuildable(typeof(AgentInsightRunResult))]
    [ModelReaderWriterBuildable(typeof(AgentInsightsOverview))]
    [ModelReaderWriterBuildable(typeof(AgentInsightSuspension))]
    [ModelReaderWriterBuildable(typeof(AgentInsightTokenUsage))]
    [ModelReaderWriterBuildable(typeof(AgentInvocationsApiDispatchPayload))]
    [ModelReaderWriterBuildable(typeof(AgentInvocationsApiRoutineAction))]
    [ModelReaderWriterBuildable(typeof(AgentResponsesApiDispatchPayload))]
    [ModelReaderWriterBuildable(typeof(AgentResponsesApiRoutineAction))]
    [ModelReaderWriterBuildable(typeof(AgentTaxonomyInput))]
    [ModelReaderWriterBuildable(typeof(AIProjectBlobReference))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnection))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnectionApiKeyCredential))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnectionBaseCredential))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnectionCustomCredential))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnectionEntraIdCredential))]
    [ModelReaderWriterBuildable(typeof(AIProjectConnectionSasCredential))]
    [ModelReaderWriterBuildable(typeof(AIProjectCosmosDBIndex))]
    [ModelReaderWriterBuildable(typeof(AIProjectDataset))]
    [ModelReaderWriterBuildable(typeof(AIProjectDeployment))]
    [ModelReaderWriterBuildable(typeof(AIProjectIndex))]
    [ModelReaderWriterBuildable(typeof(AIProjectIndexFieldMapping))]
    [ModelReaderWriterBuildable(typeof(ArtifactProfile))]
    [ModelReaderWriterBuildable(typeof(AzureAIAgentTarget))]
    [ModelReaderWriterBuildable(typeof(AzureAIModelTarget))]
    [ModelReaderWriterBuildable(typeof(AzureAISearchIndex))]
    [ModelReaderWriterBuildable(typeof(AzureOpenAIModelConfiguration))]
    [ModelReaderWriterBuildable(typeof(BlobReferenceSasCredential))]
    [ModelReaderWriterBuildable(typeof(ChartCoordinate))]
    [ModelReaderWriterBuildable(typeof(ChatSummaryMemoryItem))]
    [ModelReaderWriterBuildable(typeof(ClusterInsightResult))]
    [ModelReaderWriterBuildable(typeof(ClusterTokenUsage))]
    [ModelReaderWriterBuildable(typeof(CodeBasedEvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(ContinuousEvaluationRuleAction))]
    [ModelReaderWriterBuildable(typeof(CreateAsyncResult))]
    [ModelReaderWriterBuildable(typeof(CronTrigger))]
    [ModelReaderWriterBuildable(typeof(CustomRoutineTrigger))]
    [ModelReaderWriterBuildable(typeof(DailyRecurrenceSchedule))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJob))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJobConfiguration))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJobInputs))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJobOutput))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJobResult))]
    [ModelReaderWriterBuildable(typeof(DataGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(DataGenerationModelOptions))]
    [ModelReaderWriterBuildable(typeof(DataGenerationTokenUsage))]
    [ModelReaderWriterBuildable(typeof(DatasetCredential))]
    [ModelReaderWriterBuildable(typeof(DatasetDataGenerationJobOutput))]
    [ModelReaderWriterBuildable(typeof(DatasetEvaluatorGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(DatasetReference))]
    [ModelReaderWriterBuildable(typeof(DeleteMemoryStoreResponse))]
    [ModelReaderWriterBuildable(typeof(DeleteScopeRequest))]
    [ModelReaderWriterBuildable(typeof(DispatchRoutineResult))]
    [ModelReaderWriterBuildable(typeof(EmbeddingConfiguration))]
    [ModelReaderWriterBuildable(typeof(EndpointBasedEvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(EvalResult))]
    [ModelReaderWriterBuildable(typeof(EvalRunResultCompareItem))]
    [ModelReaderWriterBuildable(typeof(EvalRunResultComparison))]
    [ModelReaderWriterBuildable(typeof(EvalRunResultSummary))]
    [ModelReaderWriterBuildable(typeof(EvaluationComparisonInsightRequest))]
    [ModelReaderWriterBuildable(typeof(EvaluationComparisonInsightResult))]
    [ModelReaderWriterBuildable(typeof(EvaluationCredentialContent))]
    [ModelReaderWriterBuildable(typeof(EvaluationDataGenerationJob))]
    [ModelReaderWriterBuildable(typeof(EvaluationDataGenerationJobInputs))]
    [ModelReaderWriterBuildable(typeof(EvaluationDataGenerationJobOutputConfiguration))]
    [ModelReaderWriterBuildable(typeof(EvaluationResultSample))]
    [ModelReaderWriterBuildable(typeof(EvaluationRule))]
    [ModelReaderWriterBuildable(typeof(EvaluationRuleAction))]
    [ModelReaderWriterBuildable(typeof(EvaluationRuleFilter))]
    [ModelReaderWriterBuildable(typeof(EvaluationRunClusterInsightRequest))]
    [ModelReaderWriterBuildable(typeof(EvaluationRunClusterInsightResult))]
    [ModelReaderWriterBuildable(typeof(EvaluationScheduleTask))]
    [ModelReaderWriterBuildable(typeof(EvaluationsDimension))]
    [ModelReaderWriterBuildable(typeof(EvaluationTarget))]
    [ModelReaderWriterBuildable(typeof(EvaluationTaxonomy))]
    [ModelReaderWriterBuildable(typeof(EvaluationTaxonomyInput))]
    [ModelReaderWriterBuildable(typeof(EvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(EvaluatorGenerationArtifacts))]
    [ModelReaderWriterBuildable(typeof(EvaluatorGenerationInputs))]
    [ModelReaderWriterBuildable(typeof(EvaluatorGenerationJob))]
    [ModelReaderWriterBuildable(typeof(EvaluatorGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(EvaluatorGenerationTokenUsage))]
    [ModelReaderWriterBuildable(typeof(EvaluatorMetric))]
    [ModelReaderWriterBuildable(typeof(EvaluatorVersion))]
    [ModelReaderWriterBuildable(typeof(FileDataGenerationJobOutput))]
    [ModelReaderWriterBuildable(typeof(FileDataGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(FileDataset))]
    [ModelReaderWriterBuildable(typeof(FolderDataset))]
    [ModelReaderWriterBuildable(typeof(FoundryModelWarning))]
    [ModelReaderWriterBuildable(typeof(FoundryOpenAIError))]
    [ModelReaderWriterBuildable(typeof(GitHubIssueRoutineTrigger))]
    [ModelReaderWriterBuildable(typeof(HourlyRecurrenceSchedule))]
    [ModelReaderWriterBuildable(typeof(HumanEvaluationPreviewRuleAction))]
    [ModelReaderWriterBuildable(typeof(InsightCluster))]
    [ModelReaderWriterBuildable(typeof(InsightModelConfiguration))]
    [ModelReaderWriterBuildable(typeof(InsightRequest))]
    [ModelReaderWriterBuildable(typeof(InsightResult))]
    [ModelReaderWriterBuildable(typeof(InsightSample))]
    [ModelReaderWriterBuildable(typeof(InsightScheduleTask))]
    [ModelReaderWriterBuildable(typeof(InsightsMetadata))]
    [ModelReaderWriterBuildable(typeof(InsightSummary))]
    [ModelReaderWriterBuildable(typeof(InternalCreateMemoryStoreRequest))]
    [ModelReaderWriterBuildable(typeof(LoraConfig))]
    [ModelReaderWriterBuildable(typeof(ManagedAzureAISearchIndex))]
    [ModelReaderWriterBuildable(typeof(MemoryDeletionResult))]
    [ModelReaderWriterBuildable(typeof(MemoryItem))]
    [ModelReaderWriterBuildable(typeof(MemoryOperation))]
    [ModelReaderWriterBuildable(typeof(MemorySearchItem))]
    [ModelReaderWriterBuildable(typeof(MemorySearchOptions))]
    [ModelReaderWriterBuildable(typeof(MemoryStore))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreDefaultDefinition))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreDefaultOptions))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreDefinition))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreDeleteScopeResponse))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreOperationUsage))]
    [ModelReaderWriterBuildable(typeof(MemoryStoreSearchResponse))]
    [ModelReaderWriterBuildable(typeof(MemoryUpdateOptions))]
    [ModelReaderWriterBuildable(typeof(MemoryUpdateResult))]
    [ModelReaderWriterBuildable(typeof(MemoryUpdateResultDetails))]
    [ModelReaderWriterBuildable(typeof(ModelCredentialContent))]
    [ModelReaderWriterBuildable(typeof(ModelDeployment))]
    [ModelReaderWriterBuildable(typeof(ModelDeploymentSku))]
    [ModelReaderWriterBuildable(typeof(ModelPendingUploadContent))]
    [ModelReaderWriterBuildable(typeof(ModelPendingUploadResult))]
    [ModelReaderWriterBuildable(typeof(ModelSamplingParams))]
    [ModelReaderWriterBuildable(typeof(ModelSourceData))]
    [ModelReaderWriterBuildable(typeof(ModelVersion))]
    [ModelReaderWriterBuildable(typeof(MonthlyRecurrenceSchedule))]
    [ModelReaderWriterBuildable(typeof(NoAuthenticationCredentials))]
    [ModelReaderWriterBuildable(typeof(OneTimeTrigger))]
    [ModelReaderWriterBuildable(typeof(PagedConnection))]
    [ModelReaderWriterBuildable(typeof(PagedDatasetVersion))]
    [ModelReaderWriterBuildable(typeof(PagedDeployment))]
    [ModelReaderWriterBuildable(typeof(PagedEvaluationRule))]
    [ModelReaderWriterBuildable(typeof(PagedEvaluationTaxonomy))]
    [ModelReaderWriterBuildable(typeof(PagedEvaluatorVersion))]
    [ModelReaderWriterBuildable(typeof(PagedIndex))]
    [ModelReaderWriterBuildable(typeof(PagedInsight))]
    [ModelReaderWriterBuildable(typeof(PagedRedTeam))]
    [ModelReaderWriterBuildable(typeof(PagedSchedule))]
    [ModelReaderWriterBuildable(typeof(PagedScheduleRun))]
    [ModelReaderWriterBuildable(typeof(PendingUploadConfiguration))]
    [ModelReaderWriterBuildable(typeof(PendingUploadResult))]
    [ModelReaderWriterBuildable(typeof(ProceduralMemoryItem))]
    [ModelReaderWriterBuildable(typeof(ProjectsInsight))]
    [ModelReaderWriterBuildable(typeof(ProjectsRoutine))]
    [ModelReaderWriterBuildable(typeof(ProjectsSchedule))]
    [ModelReaderWriterBuildable(typeof(ProjectsScheduleTask))]
    [ModelReaderWriterBuildable(typeof(PromptBasedEvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(PromptDataGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(PromptEvaluatorGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(RecurrenceSchedule))]
    [ModelReaderWriterBuildable(typeof(RecurrenceTrigger))]
    [ModelReaderWriterBuildable(typeof(RedTeam))]
    [ModelReaderWriterBuildable(typeof(ReinforcementFineTuningDataGenerationJob))]
    [ModelReaderWriterBuildable(typeof(ReinforcementFineTuningDataGenerationJobInputs))]
    [ModelReaderWriterBuildable(typeof(ReinforcementFineTuningDataGenerationJobOutputConfiguration))]
    [ModelReaderWriterBuildable(typeof(ResponseInputTokenUsageDetails))]
    [ModelReaderWriterBuildable(typeof(ResponseOutputTokenUsageDetails))]
    [ModelReaderWriterBuildable(typeof(ResponseTool))]
    [ModelReaderWriterBuildable(typeof(RoutineAction))]
    [ModelReaderWriterBuildable(typeof(RoutineDispatchPayload))]
    [ModelReaderWriterBuildable(typeof(RoutineRun))]
    [ModelReaderWriterBuildable(typeof(RoutineTrigger))]
    [ModelReaderWriterBuildable(typeof(RubricBasedEvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(RubricGenerationInputQualityWarning))]
    [ModelReaderWriterBuildable(typeof(ScheduleRoutineTrigger))]
    [ModelReaderWriterBuildable(typeof(ScheduleRun))]
    [ModelReaderWriterBuildable(typeof(ScheduleTrigger))]
    [ModelReaderWriterBuildable(typeof(SimpleQnADataGenerationJobConfiguration))]
    [ModelReaderWriterBuildable(typeof(SimulationSeedDataGenerationJobConfiguration))]
    [ModelReaderWriterBuildable(typeof(SupervisedFineTuningDataGenerationJob))]
    [ModelReaderWriterBuildable(typeof(SupervisedFineTuningDataGenerationJobInputs))]
    [ModelReaderWriterBuildable(typeof(SupervisedFineTuningDataGenerationJobOutputConfiguration))]
    [ModelReaderWriterBuildable(typeof(TargetConfig))]
    [ModelReaderWriterBuildable(typeof(TaxonomyCategory))]
    [ModelReaderWriterBuildable(typeof(TaxonomySubCategory))]
    [ModelReaderWriterBuildable(typeof(TimerRoutineTrigger))]
    [ModelReaderWriterBuildable(typeof(ToolDescription))]
    [ModelReaderWriterBuildable(typeof(ToolUseFineTuningDataGenerationJobConfiguration))]
    [ModelReaderWriterBuildable(typeof(TracesDataGenerationJobConfiguration))]
    [ModelReaderWriterBuildable(typeof(TracesDataGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(TracesEvaluatorGenerationJobSource))]
    [ModelReaderWriterBuildable(typeof(UnknownAIProjectConnectionBaseCredential))]
    [ModelReaderWriterBuildable(typeof(UnknownAIProjectDataset))]
    [ModelReaderWriterBuildable(typeof(UnknownAIProjectDeployment))]
    [ModelReaderWriterBuildable(typeof(UnknownAIProjectIndex))]
    [ModelReaderWriterBuildable(typeof(UnknownEvaluationRuleAction))]
    [ModelReaderWriterBuildable(typeof(UnknownEvaluationTarget))]
    [ModelReaderWriterBuildable(typeof(UnknownEvaluationTaxonomyInput))]
    [ModelReaderWriterBuildable(typeof(UnknownEvaluatorDefinition))]
    [ModelReaderWriterBuildable(typeof(UnknownInsightRequest))]
    [ModelReaderWriterBuildable(typeof(UnknownInsightResult))]
    [ModelReaderWriterBuildable(typeof(UnknownInsightSample))]
    [ModelReaderWriterBuildable(typeof(UnknownMemoryItem))]
    [ModelReaderWriterBuildable(typeof(UnknownMemoryStoreDefinition))]
    [ModelReaderWriterBuildable(typeof(UnknownRecurrenceSchedule))]
    [ModelReaderWriterBuildable(typeof(UnknownScheduleTask))]
    [ModelReaderWriterBuildable(typeof(UnknownTargetConfig))]
    [ModelReaderWriterBuildable(typeof(UnknownTrigger))]
    [ModelReaderWriterBuildable(typeof(UpdateMemoryStoreRequest))]
    [ModelReaderWriterBuildable(typeof(UpdateModelVersionOptions))]
    [ModelReaderWriterBuildable(typeof(UserProfileMemoryItem))]
    [ModelReaderWriterBuildable(typeof(WeeklyRecurrenceSchedule))]
    public class AzureAIProjectsContext : ModelReaderWriterContext {
        public static AzureAIProjectsContext Default { get; }
        protected override bool TryGetTypeBuilderCore(Type type, out ModelReaderWriterTypeBuilder builder);
    }

    public static class AzureAIProjectsModelFactory {
        [Experimental("AAIP001")]
        public static AgentClusterInsightRequest AgentClusterInsightRequest(string agentName = null, InsightModelConfiguration modelConfiguration = null);
        [Experimental("AAIP001")]
        public static AgentClusterInsightResult AgentClusterInsightResult(ClusterInsightResult clusterInsight = null);
        public static AgentDataGenerationJobSource AgentDataGenerationJobSource(string description = null, string agentName = null, string agentVersion = null);
        public static AgentEvaluatorGenerationJobSource AgentEvaluatorGenerationJobSource(string description = null, string agentName = null, string agentVersion = null);
        public static AgenticIdentityPreviewCredentials AgenticIdentityPreviewCredentials();
        [Experimental("AAIP001")]
        public static AgentInsight AgentInsight(string id = null, string monitorId = null, string agentName = null, string agentVersion = null, string title = null, AgentInsightSeverity severity = default, string category = null, AgentInsightStatus status = default, int traceCount = 0, DateTimeOffset createdOn = default, DateTimeOffset updatedOn = default, string description = null, AgentInsightDetails details = null);
        [Experimental("AAIP001")]
        public static AgentInsightDetails AgentInsightDetails(IEnumerable<AgentInsightHighlightedTrace> highlightedTraces = null, IEnumerable<AgentInsightLinkedTrace> linkedTraces = null, AgentInsightRecommendedAction recommendedActions = null);
        [Experimental("AAIP001")]
        public static AgentInsightEstimatedCost AgentInsightEstimatedCost(double amount = 0);
        [Experimental("AAIP001")]
        public static AgentInsightHighlightedTrace AgentInsightHighlightedTrace(string traceId = null, string summary = null, TimeSpan durationMs = default, int? totalTokens = null, DateTimeOffset timestamp = default);
        [Experimental("AAIP001")]
        public static AgentInsightLinkedTrace AgentInsightLinkedTrace(string traceId = null, DateTimeOffset timestamp = default);
        [Experimental("AAIP001")]
        public static AgentInsightMonitor AgentInsightMonitor(string id = null, string agentName = null, bool enabled = false, double runIntervalHours = 0, string modelDeploymentName = null, DateTimeOffset? nextScheduledRunOn = null, AgentInsightEstimatedCost estimatedCost = null, AgentInsightSuspension suspension = null, AgentInsightsOverview overview = null, DateTimeOffset updatedOn = default);
        [Experimental("AAIP001")]
        public static AgentInsightMonitorCreate AgentInsightMonitorCreate(string agentName = null, bool? enabled = null, double? runIntervalHours = null, string modelDeploymentName = null);
        [Experimental("AAIP001")]
        public static AgentInsightMonitorListItem AgentInsightMonitorListItem(string id = null, string agentName = null, bool enabled = false, double runIntervalHours = 0, string modelDeploymentName = null, DateTimeOffset? nextScheduledRunOn = null, AgentInsightEstimatedCost estimatedCost = null, AgentInsightSuspension suspension = null, DateTimeOffset updatedOn = default);
        [Experimental("AAIP001")]
        public static AgentInsightProposedFix AgentInsightProposedFix(AgentInsightProposedFixKind kind = default, string text = null, IEnumerable<AgentInsightProposedFixChange> changes = null);
        [Experimental("AAIP001")]
        public static AgentInsightProposedFixChange AgentInsightProposedFixChange(string path = null, string language = null, string diff = null, AgentInsightPromptSurface? surface = null, string target = null, BinaryData oldValue = null, BinaryData newValue = null);
        [Experimental("AAIP001")]
        public static AgentInsightRecommendedAction AgentInsightRecommendedAction(AgentInsightProposedFix proposedFix = null);
        [Experimental("AAIP001")]
        public static AgentInsightRunCreate AgentInsightRunCreate(double? lookbackHours = null);
        [Experimental("AAIP001")]
        public static AgentInsightRunResult AgentInsightRunResult(int tracesInWindow = 0, int tracesAnalyzed = 0, int insightsCreated = 0, int insightsUpdated = 0, int insightsReopened = 0, AgentInsightTokenUsage tokenUsage = null);
        [Experimental("AAIP001")]
        public static AgentInsightsOverview AgentInsightsOverview(string content = null, AgentInsightOverviewSource source = default, DateTimeOffset updatedOn = default);
        [Experimental("AAIP001")]
        public static AgentInsightSuspension AgentInsightSuspension(string code = null, string message = null, DateTimeOffset occurredOn = default, IDictionary<string, BinaryData> details = null);
        [Experimental("AAIP001")]
        public static AgentInsightTokenUsage AgentInsightTokenUsage(int inputTokens = 0, int outputTokens = 0, int? cachedTokens = null, int totalTokens = 0);
        [Experimental("AAIP001")]
        public static AgentInvocationsApiDispatchPayload AgentInvocationsApiDispatchPayload(BinaryData input = null);
        [Experimental("AAIP001")]
        public static AgentInvocationsApiRoutineAction AgentInvocationsApiRoutineAction(string agentName = null, string agentEndpointId = null, BinaryData input = null, string sessionId = null);
        [Experimental("AAIP001")]
        public static AgentResponsesApiDispatchPayload AgentResponsesApiDispatchPayload(BinaryData input = null);
        [Experimental("AAIP001")]
        public static AgentResponsesApiRoutineAction AgentResponsesApiRoutineAction(string agentName = null, string agentEndpointId = null, BinaryData input = null, string conversation = null);
        [Experimental("AAIP001")]
        public static AgentTaxonomyInput AgentTaxonomyInput(EvaluationTarget target = null, IEnumerable<RiskCategory> riskCategories = null);
        public static AIProjectBlobReference AIProjectBlobReference(Uri blobUri = null, string storageAccountArmId = null, BlobReferenceSasCredential credential = null);
        public static AIProjectConnection AIProjectConnection(string name = null, string id = null, ConnectionType type = default, string target = null, bool isDefault = false, AIProjectConnectionBaseCredential credentials = null, IReadOnlyDictionary<string, string> metadata = null);
        public static AIProjectConnectionApiKeyCredential AIProjectConnectionApiKeyCredential(string apiKey = null);
        public static AIProjectConnectionBaseCredential AIProjectConnectionBaseCredential(string type = null);
        public static AIProjectConnectionCustomCredential AIProjectConnectionCustomCredential(IReadOnlyDictionary<string, string> additionalProperties = null);
        public static AIProjectConnectionEntraIdCredential AIProjectConnectionEntraIdCredential();
        public static AIProjectConnectionSasCredential AIProjectConnectionSasCredential(string sasToken = null);
        public static AIProjectCosmosDBIndex AIProjectCosmosDBIndex(string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null, string connectionName = null, string databaseName = null, string containerName = null, EmbeddingConfiguration embeddingConfiguration = null, AIProjectIndexFieldMapping fieldMapping = null);
        public static AIProjectDataset AIProjectDataset(Uri dataUri = null, string type = null, bool? isReference = null, string connectionName = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        public static AIProjectDeployment AIProjectDeployment(string type = null, string name = null);
        public static AIProjectIndex AIProjectIndex(string type = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        public static AIProjectIndexFieldMapping AIProjectIndexFieldMapping(IEnumerable<string> contentFields = null, string filepathField = null, string titleField = null, string urlField = null, IEnumerable<string> vectorFields = null, IEnumerable<string> metadataFields = null);
        [Experimental("AAIP001")]
        public static ArtifactProfile ArtifactProfile(FoundryModelArtifactProfileCategory category = default, IEnumerable<FoundryModelArtifactProfileSignal> signals = null);
        [Experimental("AAIP002")]
        public static AzureAIAgentTarget AzureAIAgentTarget(string name = null, string version = null, IEnumerable<ToolDescription> toolDescriptions = null);
        [Experimental("AAIP002")]
        public static AzureAIAgentTarget AzureAIAgentTarget(string name, string version, IEnumerable<ToolDescription> toolDescriptions, IEnumerable<ResponseTool> tools);
        public static AzureAIModelTarget AzureAIModelTarget(string model = null, ModelSamplingParams samplingParams = null);
        public static AzureAISearchIndex AzureAISearchIndex(string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null, string connectionName = null, string indexName = null, AIProjectIndexFieldMapping fieldMapping = null);
        [Experimental("AAIP001")]
        public static AzureOpenAIModelConfiguration AzureOpenAIModelConfiguration(string modelDeploymentName = null);
        public static BlobReferenceSasCredential BlobReferenceSasCredential(Uri sasUri = null);
        public static BlobReferenceSasCredential BlobReferenceSasCredential(Uri sasUri, string type);
        [Experimental("AAIP001")]
        public static ChartCoordinate ChartCoordinate(int x = 0, int y = 0, int size = 0);
        [Experimental("AAIP001")]
        public static ChatSummaryMemoryItem ChatSummaryMemoryItem(string memoryId = null, DateTimeOffset updatedAt = default, string scope = null, string content = null);
        [Experimental("AAIP001")]
        public static ClusterInsightResult ClusterInsightResult(InsightSummary summary = null, IEnumerable<InsightCluster> clusters = null, IDictionary<string, ChartCoordinate> coordinates = null);
        [Experimental("AAIP001")]
        public static ClusterTokenUsage ClusterTokenUsage(int inputTokenUsage = 0, int outputTokenUsage = 0, int totalTokenUsage = 0);
        [Experimental("AAIP001")]
        public static CodeBasedEvaluatorDefinition CodeBasedEvaluatorDefinition(BinaryData initParameters = null, BinaryData dataSchema = null, IDictionary<string, EvaluatorMetric> metrics = null, string codeText = null, string entryPoint = null, string imageTag = null, Uri blobUri = null);
        [Experimental("AAIP001")]
        public static CodeBasedEvaluatorDefinition CodeBasedEvaluatorDefinition(BinaryData initParameters, BinaryData dataSchema, IDictionary<string, EvaluatorMetric> metrics, string codeText);
        public static ContinuousEvaluationRuleAction ContinuousEvaluationRuleAction(string evalId = null, int? maxHourlyRuns = null, double? samplingRate = null);
        public static ContinuousEvaluationRuleAction ContinuousEvaluationRuleAction(string evalId, int? maxHourlyRuns);
        public static CreateAsyncResult CreateAsyncResult(Uri location = null, Uri operationResult = null);
        [Experimental("AAIP001")]
        public static CronTrigger CronTrigger(string expression = null, string timeZone = null, DateTimeOffset? startTime = null, DateTimeOffset? endTime = null);
        [Experimental("AAIP001")]
        public static CustomRoutineTrigger CustomRoutineTrigger(string provider = null, string eventName = null, IDictionary<string, BinaryData> parameters = null);
        [Experimental("AAIP001")]
        public static DailyRecurrenceSchedule DailyRecurrenceSchedule(IEnumerable<int> hours = null);
        public static DataGenerationJobConfiguration DataGenerationJobConfiguration(string type = null, float? trainSplit = null, DataGenerationModelOptions modelOptions = null);
        public static DataGenerationJobInputs DataGenerationJobInputs(string name = null, IEnumerable<DataGenerationJobSource> sources = null, DataGenerationJobConfiguration generationConfiguration = null, string scenario = null);
        public static DataGenerationJobOutput DataGenerationJobOutput(string type = null);
        public static DataGenerationJobResult DataGenerationJobResult(IEnumerable<DataGenerationJobOutput> outputs = null, int generatedSamples = 0, DataGenerationTokenUsage tokenUsage = null);
        public static DataGenerationJobSource DataGenerationJobSource(string type = null, string description = null);
        public static DataGenerationModelOptions DataGenerationModelOptions(string model = null);
        public static DataGenerationTokenUsage DataGenerationTokenUsage(long promptTokens = 0, long completionTokens = 0, long totalTokens = 0);
        public static DatasetCredential DatasetCredential(AIProjectBlobReference blobReference = null);
        public static DatasetDataGenerationJobOutput DatasetDataGenerationJobOutput(string id = null, string name = null, string version = null, string description = null, IReadOnlyDictionary<string, string> tags = null);
        public static DatasetEvaluatorGenerationJobSource DatasetEvaluatorGenerationJobSource(string description = null, string name = null, string version = null);
        public static DatasetReference DatasetReference(string name = null, string version = null);
        [Experimental("AAIP001")]
        public static DeleteMemoryStoreResponse DeleteMemoryStoreResponse(string name = null, bool isDeleted = false);
        [Experimental("AAIP001")]
        public static DispatchRoutineResult DispatchRoutineResult(string dispatchId = null, string actionCorrelationId = null, string taskId = null);
        public static EmbeddingConfiguration EmbeddingConfiguration(string modelDeploymentName = null, string embeddingField = null);
        [Experimental("AAIP001")]
        public static EndpointBasedEvaluatorDefinition EndpointBasedEvaluatorDefinition(BinaryData initParameters = null, BinaryData dataSchema = null, IDictionary<string, EvaluatorMetric> metrics = null, string connectionName = null);
        [Experimental("AAIP001")]
        public static EvalResult EvalResult(string name = null, string type = null, float score = 0, bool isPassed = false);
        [Experimental("AAIP001")]
        public static EvalRunResultCompareItem EvalRunResultCompareItem(string treatmentRunId = null, EvalRunResultSummary treatmentRunSummary = null, float deltaEstimate = 0, float pValue = 0, TreatmentEffectType treatmentEffect = default);
        [Experimental("AAIP001")]
        public static EvalRunResultComparison EvalRunResultComparison(string testingCriteria = null, string metricName = null, string evaluatorName = null, EvalRunResultSummary baselineRunSummary = null, IEnumerable<EvalRunResultCompareItem> compareItems = null);
        [Experimental("AAIP001")]
        public static EvalRunResultSummary EvalRunResultSummary(string runId = null, int sampleCount = 0, float average = 0, float standardDeviation = 0);
        [Experimental("AAIP001")]
        public static EvaluationComparisonInsightRequest EvaluationComparisonInsightRequest(string evalId = null, string baselineRunId = null, IEnumerable<string> treatmentRunIds = null);
        [Experimental("AAIP001")]
        public static EvaluationComparisonInsightResult EvaluationComparisonInsightResult(IEnumerable<EvalRunResultComparison> comparisons = null, string method = null);
        public static EvaluationCredentialContent EvaluationCredentialContent(Uri blobUri = null);
        public static EvaluationDataGenerationJobInputs EvaluationDataGenerationJobInputs(string name = null, IEnumerable<DataGenerationJobSource> sources = null, DataGenerationJobConfiguration generationConfiguration = null, EvaluationDataGenerationJobOutputConfiguration outputConfiguration = null);
        public static EvaluationDataGenerationJobOutputConfiguration EvaluationDataGenerationJobOutputConfiguration(string name = null, string description = null, IDictionary<string, string> tags = null, DataGenerationJobOutputWriteMode? writeMode = null);
        [Experimental("AAIP001")]
        public static EvaluationResultSample EvaluationResultSample(string id = null, IDictionary<string, BinaryData> features = null, IDictionary<string, BinaryData> correlationInfo = null, EvalResult evaluationResult = null);
        public static EvaluationRule EvaluationRule(string id = null, string displayName = null, string description = null, EvaluationRuleAction action = null, EvaluationRuleFilter filter = null, EvaluationRuleEventType eventType = default, bool enabled = false, IReadOnlyDictionary<string, string> systemData = null);
        public static EvaluationRuleAction EvaluationRuleAction(string type = null);
        public static EvaluationRuleFilter EvaluationRuleFilter(string agentName = null);
        [Experimental("AAIP001")]
        public static EvaluationRunClusterInsightRequest EvaluationRunClusterInsightRequest(string evalId = null, IEnumerable<string> runIds = null, InsightModelConfiguration modelConfiguration = null);
        [Experimental("AAIP001")]
        public static EvaluationRunClusterInsightResult EvaluationRunClusterInsightResult(ClusterInsightResult clusterInsight = null);
        [Experimental("AAIP001")]
        public static EvaluationScheduleTask EvaluationScheduleTask(IDictionary<string, string> configuration = null, string evalId = null, BinaryData evalRun = null);
        public static EvaluationsDimension EvaluationsDimension(string id = null, string description = null, int weight = 0, bool? isAlwaysApplicable = null);
        public static EvaluationTarget EvaluationTarget(string type = null);
        [Experimental("AAIP001")]
        public static EvaluationTaxonomy EvaluationTaxonomy(string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null, EvaluationTaxonomyInput taxonomyInput = null, IEnumerable<TaxonomyCategory> taxonomyCategories = null, IDictionary<string, string> properties = null);
        [Experimental("AAIP001")]
        public static EvaluationTaxonomyInput EvaluationTaxonomyInput(string type = null);
        public static EvaluatorDefinition EvaluatorDefinition(string type = null, BinaryData initParameters = null, BinaryData dataSchema = null, IDictionary<string, EvaluatorMetric> metrics = null);
        public static EvaluatorGenerationArtifacts EvaluatorGenerationArtifacts(DatasetReference reference = null, IEnumerable<string> datasetRowKinds = null);
        public static EvaluatorGenerationInputs EvaluatorGenerationInputs(IEnumerable<EvaluatorGenerationJobSource> sources = null, string model = null, string evaluatorName = null, string evaluatorDisplayName = null, string description = null);
        public static EvaluatorGenerationJobSource EvaluatorGenerationJobSource(string type = null);
        public static EvaluatorGenerationTokenUsage EvaluatorGenerationTokenUsage(long inputTokens = 0, long outputTokens = 0, long totalTokens = 0);
        public static EvaluatorMetric EvaluatorMetric(EvaluatorMetricType? type = null, EvaluatorMetricDirection? desirableDirection = null, float? minValue = null, float? maxValue = null, float? threshold = null, bool? isPrimary = null);
        public static EvaluatorMetric EvaluatorMetric(EvaluatorMetricType? type, EvaluatorMetricDirection? desirableDirection, float? minValue, float? maxValue, bool? isPrimary);
        public static EvaluatorVersion EvaluatorVersion(string displayName = null, IDictionary<string, string> metadata = null, EvaluatorType evaluatorType = default, IEnumerable<EvaluatorCategory> categories = null, IEnumerable<ProjectsEvaluationLevel> supportedEvaluationLevels = null, EvaluatorDefinition definition = null, EvaluatorGenerationArtifacts generationArtifacts = null, string generationJobId = null, IEnumerable<GenerationWarningType> warnings = null, string createdBy = null, string createdAt = null, string modifiedAt = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        public static EvaluatorVersion EvaluatorVersion(string displayName, IDictionary<string, string> metadata, EvaluatorType evaluatorType, IEnumerable<EvaluatorCategory> categories, EvaluatorDefinition definition, string createdBy, string createdAt, string modifiedAt, string id, string name, string version, string description, IDictionary<string, string> tags);
        [Experimental("AAIP001")]
        public static FileDataGenerationJobOutput FileDataGenerationJobOutput(string id = null, string filename = null);
        public static FileDataGenerationJobSource FileDataGenerationJobSource(string description = null, string id = null);
        public static FileDataset FileDataset(Uri dataUri = null, bool? isReference = null, string connectionName = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        public static FolderDataset FolderDataset(Uri dataUri = null, bool? isReference = null, string connectionName = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        [Experimental("AAIP001")]
        public static FoundryModelWarning FoundryModelWarning(FoundryModelWarningCode? code = null, string message = null);
        [Experimental("AAIP001")]
        public static GitHubIssueRoutineTrigger GitHubIssueRoutineTrigger(string connectionId = null, string owner = null, string repository = null, GitHubIssueEvent issueEvent = default);
        [Experimental("AAIP001")]
        public static HourlyRecurrenceSchedule HourlyRecurrenceSchedule();
        [Experimental("AAIP001")]
        public static HumanEvaluationPreviewRuleAction HumanEvaluationPreviewRuleAction(string templateId = null);
        [Experimental("AAIP001")]
        public static InsightCluster InsightCluster(string id = null, string label = null, string suggestion = null, string suggestionTitle = null, string description = null, int weight = 0, IEnumerable<InsightCluster> subClusters = null, IEnumerable<InsightSample> samples = null);
        [Experimental("AAIP001")]
        public static InsightModelConfiguration InsightModelConfiguration(string modelDeploymentName = null);
        [Experimental("AAIP001")]
        public static InsightRequest InsightRequest(string type = null);
        [Experimental("AAIP001")]
        public static InsightResult InsightResult(string type = null);
        [Experimental("AAIP001")]
        public static InsightSample InsightSample(string id = null, string type = null, IDictionary<string, BinaryData> features = null, IDictionary<string, BinaryData> correlationInfo = null);
        [Experimental("AAIP001")]
        public static InsightScheduleTask InsightScheduleTask(IDictionary<string, string> configuration = null, ProjectsInsight insight = null);
        [Experimental("AAIP001")]
        public static InsightsMetadata InsightsMetadata(DateTimeOffset createdAt = default, DateTimeOffset? completedAt = null);
        [Experimental("AAIP001")]
        public static InsightSummary InsightSummary(int sampleCount = 0, int uniqueSubclusterCount = 0, int uniqueClusterCount = 0, string methodName = null, ClusterTokenUsage usage = null);
        [Experimental("AAIP001")]
        public static LoraConfig LoraConfig(int? rank = null, int? alpha = null, IEnumerable<string> targetModules = null, float? dropout = null);
        public static ManagedAzureAISearchIndex ManagedAzureAISearchIndex(string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null, string vectorStoreId = null);
        [Experimental("AAIP001")]
        public static MemoryDeletionResult MemoryDeletionResult(string memoryId = null, bool deleted = false);
        [Experimental("AAIP001")]
        public static MemoryItem MemoryItem(string memoryId = null, DateTimeOffset updatedAt = default, string scope = null, string content = null, string kind = null);
        [Experimental("AAIP001")]
        public static MemoryOperation MemoryOperation(MemoryOperationKind kind = default, MemoryItem memoryItem = null);
        [Experimental("AAIP001")]
        public static MemorySearchItem MemorySearchItem(MemoryItem memoryItem = null);
        [Experimental("AAIP001")]
        public static MemorySearchOptions MemorySearchOptions(string scope = null, IEnumerable<ResponseItem> items = null, string previousSearchId = null, MemorySearchResultOptions resultOptions = null);
        [Experimental("AAIP001")]
        public static MemoryStore MemoryStore(string id = null, DateTimeOffset createdAt = default, DateTimeOffset updatedAt = default, string name = null, string description = null, IDictionary<string, string> metadata = null, MemoryStoreDefinition definition = null);
        [Experimental("AAIP001")]
        public static MemoryStoreDefaultDefinition MemoryStoreDefaultDefinition(string chatModel = null, string embeddingModel = null, MemoryStoreDefaultOptions options = null);
        [Experimental("AAIP001")]
        public static MemoryStoreDefaultOptions MemoryStoreDefaultOptions(bool isUserProfileEnabled = false, string userProfileDetails = null, bool isChatSummaryEnabled = false, bool? isProceduralMemoryEnabled = null, TimeSpan? defaultTtlSeconds = null);
        [Experimental("AAIP001")]
        public static MemoryStoreDefaultOptions MemoryStoreDefaultOptions(bool isUserProfileEnabled, string userProfileDetails, bool isChatSummaryEnabled);
        [Experimental("AAIP001")]
        public static MemoryStoreDefinition MemoryStoreDefinition(string kind = null);
        [Experimental("AAIP001")]
        public static MemoryStoreDeleteScopeResponse MemoryStoreDeleteScopeResponse(string name = null, string scope = null, bool isDeleted = false);
        [Experimental("AAIP001")]
        public static MemoryStoreOperationUsage MemoryStoreOperationUsage(int embeddingTokens = 0, long inputTokens = 0, ResponseInputTokenUsageDetails inputTokensDetails = null, long outputTokens = 0, ResponseOutputTokenUsageDetails outputTokensDetails = null, long totalTokens = 0);
        [Experimental("AAIP001")]
        public static MemoryStoreSearchResponse MemoryStoreSearchResponse(string searchId = null, IEnumerable<MemorySearchItem> memories = null, MemoryStoreOperationUsage usage = null);
        [Experimental("AAIP002")]
        public static MemoryUpdateOptions MemoryUpdateOptions(string scope = null, IEnumerable<ResponseItem> items = null, string previousUpdateId = null, int? updateDelay = null);
        [Experimental("AAIP001")]
        public static MemoryUpdateResultDetails MemoryUpdateResultDetails(IEnumerable<MemoryOperation> memoryOperations = null, MemoryStoreOperationUsage usage = null);
        [Experimental("AAIP001")]
        public static ModelCredentialContent ModelCredentialContent(Uri blobUri = null);
        public static ModelDeployment ModelDeployment(string name = null, string modelName = null, string modelVersion = null, string modelPublisher = null, IReadOnlyDictionary<string, string> capabilities = null, ModelDeploymentSku sku = null, string connectionName = null);
        public static ModelDeploymentSku ModelDeploymentSku(long capacity = 0, string family = null, string name = null, string size = null, string tier = null);
        [Experimental("AAIP001")]
        public static ModelPendingUploadContent ModelPendingUploadContent(string pendingUploadId = null, string connectionName = null);
        [Experimental("AAIP001")]
        public static ModelPendingUploadResult ModelPendingUploadResult(AIProjectBlobReference blobReference = null, string pendingUploadId = null, string version = null);
        public static ModelSamplingParams ModelSamplingParams(float temperature = 0, float topP = 0, int seed = 0, int maxCompletionTokens = 0);
        [Experimental("AAIP001")]
        public static ModelSourceData ModelSourceData(FoundryModelSourceType? sourceType = null, string jobId = null);
        [Experimental("AAIP001")]
        public static ModelVersion ModelVersion(Uri blobUri = null, FoundryModelWeightType? weightType = null, string baseModel = null, ModelSourceData source = null, LoraConfig loraConfig = null, ArtifactProfile artifactProfile = null, IEnumerable<FoundryModelWarning> warnings = null, string id = null, string name = null, string version = null, string description = null, IDictionary<string, string> tags = null);
        [Experimental("AAIP001")]
        public static MonthlyRecurrenceSchedule MonthlyRecurrenceSchedule(IEnumerable<int> daysOfMonth = null);
        public static NoAuthenticationCredentials NoAuthenticationCredentials();
        [Experimental("AAIP001")]
        public static OneTimeTrigger OneTimeTrigger(DateTimeOffset triggerAt = default, string timeZone = null);
        public static PendingUploadConfiguration PendingUploadConfiguration(string pendingUploadId = null, string connectionName = null);
        public static PendingUploadConfiguration PendingUploadConfiguration(string pendingUploadId, string connectionName, PendingUploadType pendingUploadType);
        public static PendingUploadResult PendingUploadResult(AIProjectBlobReference blobReference = null, string pendingUploadId = null, string version = null);
        public static PendingUploadResult PendingUploadResult(AIProjectBlobReference blobReference, string pendingUploadId, string version, PendingUploadType pendingUploadType);
        [Experimental("AAIP001")]
        public static ProceduralMemoryItem ProceduralMemoryItem(string memoryId = null, DateTimeOffset updatedAt = default, string scope = null, string content = null);
        [Experimental("AAIP001")]
        public static ProjectsInsight ProjectsInsight(string id = null, InsightsMetadata metadata = null, OperationStatus state = default, string displayName = null, InsightRequest request = null, InsightResult result = null);
        [Experimental("AAIP001")]
        public static ProjectsRoutine ProjectsRoutine(string name = null, string description = null, bool isEnabled = false, IDictionary<string, RoutineTrigger> triggers = null, RoutineAction action = null, DateTimeOffset? createdOn = null, DateTimeOffset? updatedOn = null);
        [Experimental("AAIP001")]
        public static ProjectsSchedule ProjectsSchedule(string id = null, string displayName = null, string description = null, bool enabled = false, ScheduleProvisioningStatus? provisioningStatus = null, ScheduleTrigger trigger = null, ProjectsScheduleTask task = null, IDictionary<string, string> tags = null, IDictionary<string, string> properties = null, IReadOnlyDictionary<string, string> systemData = null);
        [Experimental("AAIP001")]
        public static ProjectsScheduleTask ProjectsScheduleTask(string type = null, IDictionary<string, string> configuration = null);
        [Experimental("AAIP001")]
        public static PromptBasedEvaluatorDefinition PromptBasedEvaluatorDefinition(BinaryData initParameters = null, BinaryData dataSchema = null, IDictionary<string, EvaluatorMetric> metrics = null, string promptText = null);
        public static PromptDataGenerationJobSource PromptDataGenerationJobSource(string description = null, string prompt = null);
        public static PromptEvaluatorGenerationJobSource PromptEvaluatorGenerationJobSource(string description = null, string prompt = null);
        [Experimental("AAIP001")]
        public static RecurrenceSchedule RecurrenceSchedule(string type = null);
        [Experimental("AAIP001")]
        public static RecurrenceTrigger RecurrenceTrigger(DateTimeOffset? startTime = null, DateTimeOffset? endTime = null, string timeZone = null, int interval = 0, RecurrenceSchedule schedule = null);
        [Experimental("AAIP001")]
        public static RedTeam RedTeam(string name = null, string displayName = null, int? turnCount = null, IEnumerable<AttackStrategy> attackStrategies = null, bool? isSimulationOnly = null, IEnumerable<RiskCategory> riskCategories = null, string applicationScenario = null, IDictionary<string, string> tags = null, IDictionary<string, string> properties = null, string status = null, TargetConfig target = null);
        [Experimental("AAIP001")]
        public static ReinforcementFineTuningDataGenerationJobInputs ReinforcementFineTuningDataGenerationJobInputs(string name = null, IEnumerable<DataGenerationJobSource> sources = null, DataGenerationJobConfiguration generationConfiguration = null, ReinforcementFineTuningDataGenerationJobOutputConfiguration outputConfiguration = null);
        [Experimental("AAIP001")]
        public static ReinforcementFineTuningDataGenerationJobOutputConfiguration ReinforcementFineTuningDataGenerationJobOutputConfiguration(string name = null, DataGenerationJobOutputWriteMode? writeMode = null, string mergeFileId = null);
        [Experimental("AAIP001")]
        public static RoutineAction RoutineAction(string type = null);
        [Experimental("AAIP001")]
        public static RoutineDispatchPayload RoutineDispatchPayload(string type = null);
        [Experimental("AAIP001")]
        public static RoutineRun RoutineRun(string id = null, BinaryData statusInternal = null, RoutineRunPhase? phase = null, RoutineTriggerKind? triggerType = null, string triggerName = null, IDictionary<string, BinaryData> triggerEventPayload = null, RoutineAttemptSource? attemptSource = null, RoutineActionKind? actionType = null, string agentId = null, string agentEndpointId = null, string conversationId = null, string sessionId = null, DateTimeOffset? triggeredOn = null, DateTimeOffset? scheduledFireOn = null, DateTimeOffset? startedOn = null, DateTimeOffset? endedOn = null, string dispatchId = null, string actionCorrelationId = null, string responseId = null, string taskId = null, int? errorStatusCode = null, string errorType = null, string errorMessage = null);
        [Experimental("AAIP001")]
        public static RoutineTrigger RoutineTrigger(string type = null);
        public static RubricBasedEvaluatorDefinition RubricBasedEvaluatorDefinition(BinaryData initParameters = null, BinaryData dataSchema = null, IDictionary<string, EvaluatorMetric> metrics = null, IEnumerable<EvaluationsDimension> dimensions = null, float? passThreshold = null);
        public static RubricGenerationInputQualityWarning RubricGenerationInputQualityWarning(RubricGenerationInputQualityWarningCode code = default, RubricGenerationInputQualityWarningSeverity severity = default, string message = null, RubricGenerationInputQualityWarningSource source = default, int? sourceIndex = null);
        [Experimental("AAIP001")]
        public static ScheduleRoutineTrigger ScheduleRoutineTrigger(string cronExpression = null, string timeZone = null);
        [Experimental("AAIP001")]
        public static ScheduleRun ScheduleRun(string runId = null, string scheduleId = null, bool success = false, DateTimeOffset? triggerTime = null, string error = null, IReadOnlyDictionary<string, string> properties = null);
        [Experimental("AAIP001")]
        public static ScheduleTrigger ScheduleTrigger(string type = null);
        [Experimental("AAIP001")]
        public static SimpleQnADataGenerationJobConfiguration SimpleQnADataGenerationJobConfiguration(float? trainSplit = null, DataGenerationModelOptions modelOptions = null, int maxSamples = 0, IEnumerable<SimpleQnAFineTuningQuestionType> questionTypes = null);
        public static SimulationSeedDataGenerationJobConfiguration SimulationSeedDataGenerationJobConfiguration(float? trainSplit = null, DataGenerationModelOptions modelOptions = null, int maxSamples = 0);
        [Experimental("AAIP001")]
        public static SupervisedFineTuningDataGenerationJobInputs SupervisedFineTuningDataGenerationJobInputs(string name = null, IEnumerable<DataGenerationJobSource> sources = null, DataGenerationJobConfiguration generationConfiguration = null, SupervisedFineTuningDataGenerationJobOutputConfiguration outputConfiguration = null);
        [Experimental("AAIP001")]
        public static SupervisedFineTuningDataGenerationJobOutputConfiguration SupervisedFineTuningDataGenerationJobOutputConfiguration(string name = null, DataGenerationJobOutputWriteMode? writeMode = null, string mergeFileId = null);
        [Experimental("AAIP001")]
        public static TargetConfig TargetConfig(string type = null);
        [Experimental("AAIP001")]
        public static TaxonomyCategory TaxonomyCategory(string id = null, string name = null, string description = null, RiskCategory riskCategory = default, IEnumerable<TaxonomySubCategory> subCategories = null, IDictionary<string, string> properties = null);
        [Experimental("AAIP001")]
        public static TaxonomySubCategory TaxonomySubCategory(string id = null, string name = null, string description = null, bool isEnabled = false, IDictionary<string, string> properties = null);
        [Experimental("AAIP001")]
        public static TimerRoutineTrigger TimerRoutineTrigger(DateTimeOffset? at = null);
        public static ToolDescription ToolDescription(string name = null, string description = null);
        [Experimental("AAIP001")]
        public static ToolUseFineTuningDataGenerationJobConfiguration ToolUseFineTuningDataGenerationJobConfiguration(float? trainSplit = null, DataGenerationModelOptions modelOptions = null, int maxSamples = 0);
        public static TracesDataGenerationJobConfiguration TracesDataGenerationJobConfiguration(float? trainSplit = null, DataGenerationModelOptions modelOptions = null, int? maxSamples = null, bool? redactPrivateContent = null);
        public static TracesDataGenerationJobSource TracesDataGenerationJobSource(string description = null, string agentId = null, string agentName = null, string agentVersion = null, DateTimeOffset startsOn = default, DateTimeOffset? endsOn = null, IEnumerable<string> traceIds = null);
        public static TracesEvaluatorGenerationJobSource TracesEvaluatorGenerationJobSource(string description = null, string agentId = null, string agentName = null, string agentVersion = null, DateTimeOffset startsOn = default, DateTimeOffset? endsOn = null);
        [Experimental("AAIP001")]
        public static UpdateModelVersionOptions UpdateModelVersionOptions(string description = null, IDictionary<string, string> tags = null);
        [Experimental("AAIP001")]
        public static UserProfileMemoryItem UserProfileMemoryItem(string memoryId = null, DateTimeOffset updatedAt = default, string scope = null, string content = null);
        [Experimental("AAIP001")]
        public static WeeklyRecurrenceSchedule WeeklyRecurrenceSchedule(IEnumerable<DayOfWeek> daysOfWeek = null);
    }

    public class AzureAISearchIndex : AIProjectIndex, IJsonModel<AzureAISearchIndex>, IPersistableModel<AzureAISearchIndex> {
        public AzureAISearchIndex();
        public AzureAISearchIndex(string connectionName, string indexName);
        public string ConnectionName { get; set; }
        public AIProjectIndexFieldMapping FieldMapping { get; set; }
        public string IndexName { get; set; }
        protected override AIProjectIndex JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectIndex PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AzureAISearchIndex IJsonModel<AzureAISearchIndex>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AzureAISearchIndex>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AzureAISearchIndex IPersistableModel<AzureAISearchIndex>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AzureAISearchIndex>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AzureAISearchIndex>.Write(ModelReaderWriterOptions options);
    }

    public class BlobReferenceSasCredential : IJsonModel<BlobReferenceSasCredential>, IPersistableModel<BlobReferenceSasCredential> {
        public Uri SasUri { get; }
        public string Type { get; }
        protected virtual BlobReferenceSasCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual BlobReferenceSasCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        BlobReferenceSasCredential IJsonModel<BlobReferenceSasCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<BlobReferenceSasCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        BlobReferenceSasCredential IPersistableModel<BlobReferenceSasCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<BlobReferenceSasCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<BlobReferenceSasCredential>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct ConnectionType : IEquatable<ConnectionType> {
        public ConnectionType(string value);
        public static ConnectionType APIKey { get; }
        public static ConnectionType ApplicationConfiguration { get; }
        public static ConnectionType ApplicationInsights { get; }
        public static ConnectionType AzureAISearch { get; }
        public static ConnectionType AzureBlobStorage { get; }
        public static ConnectionType AzureOpenAI { get; }
        public static ConnectionType AzureStorageAccount { get; }
        public static ConnectionType CosmosDB { get; }
        public static ConnectionType Custom { get; }
        public static ConnectionType OpenAPI { get; }
        public static ConnectionType RemoteA2A { get; }
        public static ConnectionType RemoteTool { get; }
        public static bool operator ==(ConnectionType left, ConnectionType right);
        public static implicit operator ConnectionType(string value);
        public static implicit operator ConnectionType?(string value);
        public static bool operator !=(ConnectionType left, ConnectionType right);
        public bool Equals(ConnectionType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class CreateAsyncResult : IJsonModel<CreateAsyncResult>, IPersistableModel<CreateAsyncResult> {
        public Uri Location { get; }
        public Uri OperationResult { get; }
        public static explicit operator CreateAsyncResult(ClientResult result);
        protected virtual CreateAsyncResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual CreateAsyncResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        CreateAsyncResult IJsonModel<CreateAsyncResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<CreateAsyncResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        CreateAsyncResult IPersistableModel<CreateAsyncResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<CreateAsyncResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<CreateAsyncResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class CustomRoutineTrigger : RoutineTrigger, IJsonModel<CustomRoutineTrigger>, IPersistableModel<CustomRoutineTrigger> {
        public CustomRoutineTrigger(string provider, IDictionary<string, BinaryData> parameters);
        public string EventName { get; set; }
        public IDictionary<string, BinaryData> Parameters { get; }
        public string Provider { get; set; }
        protected override RoutineTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        CustomRoutineTrigger IJsonModel<CustomRoutineTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<CustomRoutineTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        CustomRoutineTrigger IPersistableModel<CustomRoutineTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<CustomRoutineTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<CustomRoutineTrigger>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownDataGenerationJob))]
    public abstract class DataGenerationJob : IJsonModel<DataGenerationJob>, IPersistableModel<DataGenerationJob> {
        public DateTimeOffset CreatedOn { get; }
        public DateTimeOffset? FinishedOn { get; }
        public DataGenerationJobConfiguration GenerationConfiguration { get; }
        public string Id { get; }
        public string Name { get; }
        public DataGenerationJobResult Result { get; }
        public IList<DataGenerationJobSource> Sources { get; }
        public ProjectsJobStatus Status { get; }
        public static explicit operator DataGenerationJob(ClientResult result);
        protected virtual DataGenerationJob JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJob PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJob IJsonModel<DataGenerationJob>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJob>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJob IPersistableModel<DataGenerationJob>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJob>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJob>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownDataGenerationJobConfiguration))]
    public abstract class DataGenerationJobConfiguration : IJsonModel<DataGenerationJobConfiguration>, IPersistableModel<DataGenerationJobConfiguration> {
        public DataGenerationModelOptions ModelOptions { get; set; }
        public float? TrainSplit { get; set; }
        protected virtual DataGenerationJobConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJobConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJobConfiguration IJsonModel<DataGenerationJobConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJobConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJobConfiguration IPersistableModel<DataGenerationJobConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJobConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJobConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownDataGenerationJobInputs))]
    public abstract class DataGenerationJobInputs : IJsonModel<DataGenerationJobInputs>, IPersistableModel<DataGenerationJobInputs> {
        public DataGenerationJobConfiguration GenerationConfiguration { get; }
        public string Name { get; }
        public IList<DataGenerationJobSource> Sources { get; }
        public static implicit operator BinaryContent(DataGenerationJobInputs dataGenerationJobInputs);
        protected virtual DataGenerationJobInputs JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJobInputs PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJobInputs IJsonModel<DataGenerationJobInputs>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJobInputs>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJobInputs IPersistableModel<DataGenerationJobInputs>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJobInputs>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJobInputs>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownDataGenerationJobOutput))]
    public abstract class DataGenerationJobOutput : IJsonModel<DataGenerationJobOutput>, IPersistableModel<DataGenerationJobOutput> {
        protected virtual DataGenerationJobOutput JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJobOutput PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJobOutput IJsonModel<DataGenerationJobOutput>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJobOutput>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJobOutput IPersistableModel<DataGenerationJobOutput>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJobOutput>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJobOutput>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct DataGenerationJobOutputWriteMode : IEquatable<DataGenerationJobOutputWriteMode> {
        public DataGenerationJobOutputWriteMode(string value);
        public static DataGenerationJobOutputWriteMode Merge { get; }
        public static DataGenerationJobOutputWriteMode Overwrite { get; }
        public static bool operator ==(DataGenerationJobOutputWriteMode left, DataGenerationJobOutputWriteMode right);
        public static implicit operator DataGenerationJobOutputWriteMode(string value);
        public static implicit operator DataGenerationJobOutputWriteMode?(string value);
        public static bool operator !=(DataGenerationJobOutputWriteMode left, DataGenerationJobOutputWriteMode right);
        public bool Equals(DataGenerationJobOutputWriteMode other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class DataGenerationJobResult : IJsonModel<DataGenerationJobResult>, IPersistableModel<DataGenerationJobResult> {
        public int GeneratedSamples { get; }
        public IList<DataGenerationJobOutput> Outputs { get; }
        public DataGenerationTokenUsage TokenUsage { get; }
        public static explicit operator DataGenerationJobResult(ClientResult result);
        protected virtual DataGenerationJobResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJobResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJobResult IJsonModel<DataGenerationJobResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJobResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJobResult IPersistableModel<DataGenerationJobResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJobResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJobResult>.Write(ModelReaderWriterOptions options);
    }

    public class DataGenerationJobs {
        protected DataGenerationJobs();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult<DataGenerationJob> Cancel(string jobId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<DataGenerationJob>> CancelAsync(string jobId, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual ClientResult<DataGenerationJob> Create(DataGenerationJobInputs job, string operationId = null, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual OperationResult Create(bool waitUntilCompleted, DataGenerationJobInputs job, string operationId = null, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<ClientResult<DataGenerationJob>> CreateAsync(DataGenerationJobInputs job, string operationId = null, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> CreateAsync(bool waitUntilCompleted, DataGenerationJobInputs job, string operationId = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string jobId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string jobId, CancellationToken cancellationToken = default);
        public virtual ClientResult<DataGenerationJob> Get(string jobId, CancellationToken cancellationToken = default);
        public virtual CollectionResult<DataGenerationJob> GetAll(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<DataGenerationJob> GetAllAsync(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<DataGenerationJob>> GetAsync(string jobId, CancellationToken cancellationToken = default);
    }

    [PersistableModelProxy(typeof(UnknownDataGenerationJobSource))]
    public abstract class DataGenerationJobSource : IJsonModel<DataGenerationJobSource>, IPersistableModel<DataGenerationJobSource> {
        public virtual string Description { get; set; }
        protected virtual DataGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationJobSource IJsonModel<DataGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationJobSource IPersistableModel<DataGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class DataGenerationModelOptions : IJsonModel<DataGenerationModelOptions>, IPersistableModel<DataGenerationModelOptions> {
        public DataGenerationModelOptions(string model);
        public string Model { get; set; }
        protected virtual DataGenerationModelOptions JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationModelOptions PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationModelOptions IJsonModel<DataGenerationModelOptions>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationModelOptions>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationModelOptions IPersistableModel<DataGenerationModelOptions>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationModelOptions>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationModelOptions>.Write(ModelReaderWriterOptions options);
    }

    public class DataGenerationTokenUsage : IJsonModel<DataGenerationTokenUsage>, IPersistableModel<DataGenerationTokenUsage> {
        public long CompletionTokens { get; }
        public long PromptTokens { get; }
        public long TotalTokens { get; }
        protected virtual DataGenerationTokenUsage JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DataGenerationTokenUsage PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DataGenerationTokenUsage IJsonModel<DataGenerationTokenUsage>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DataGenerationTokenUsage>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DataGenerationTokenUsage IPersistableModel<DataGenerationTokenUsage>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DataGenerationTokenUsage>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DataGenerationTokenUsage>.Write(ModelReaderWriterOptions options);
    }

    public class DatasetCredential : IJsonModel<DatasetCredential>, IPersistableModel<DatasetCredential> {
        public AIProjectBlobReference BlobReference { get; }
        public static explicit operator DatasetCredential(ClientResult result);
        protected virtual DatasetCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DatasetCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DatasetCredential IJsonModel<DatasetCredential>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DatasetCredential>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DatasetCredential IPersistableModel<DatasetCredential>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DatasetCredential>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DatasetCredential>.Write(ModelReaderWriterOptions options);
    }

    public class DatasetDataGenerationJobOutput : DataGenerationJobOutput, IJsonModel<DatasetDataGenerationJobOutput>, IPersistableModel<DatasetDataGenerationJobOutput> {
        public string Description { get; }
        public string Id { get; }
        public string Name { get; }
        public IReadOnlyDictionary<string, string> Tags { get; }
        public string Version { get; }
        protected override DataGenerationJobOutput JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobOutput PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DatasetDataGenerationJobOutput IJsonModel<DatasetDataGenerationJobOutput>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DatasetDataGenerationJobOutput>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DatasetDataGenerationJobOutput IPersistableModel<DatasetDataGenerationJobOutput>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DatasetDataGenerationJobOutput>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DatasetDataGenerationJobOutput>.Write(ModelReaderWriterOptions options);
    }

    public class DatasetEvaluatorGenerationJobSource : EvaluatorGenerationJobSource, IJsonModel<DatasetEvaluatorGenerationJobSource>, IPersistableModel<DatasetEvaluatorGenerationJobSource> {
        public DatasetEvaluatorGenerationJobSource(string name);
        public string Description { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        protected override EvaluatorGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DatasetEvaluatorGenerationJobSource IJsonModel<DatasetEvaluatorGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DatasetEvaluatorGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DatasetEvaluatorGenerationJobSource IPersistableModel<DatasetEvaluatorGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DatasetEvaluatorGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DatasetEvaluatorGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class DatasetReference : IJsonModel<DatasetReference>, IPersistableModel<DatasetReference> {
        public string Name { get; }
        public string Version { get; }
        protected virtual DatasetReference JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DatasetReference PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DatasetReference IJsonModel<DatasetReference>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DatasetReference>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DatasetReference IPersistableModel<DatasetReference>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DatasetReference>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DatasetReference>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class DispatchRoutineResult : IJsonModel<DispatchRoutineResult>, IPersistableModel<DispatchRoutineResult> {
        public DispatchRoutineResult();
        public string ActionCorrelationId { get; set; }
        public string DispatchId { get; set; }
        public string TaskId { get; set; }
        public static explicit operator DispatchRoutineResult(ClientResult result);
        protected virtual DispatchRoutineResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DispatchRoutineResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DispatchRoutineResult IJsonModel<DispatchRoutineResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DispatchRoutineResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DispatchRoutineResult IPersistableModel<DispatchRoutineResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DispatchRoutineResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DispatchRoutineResult>.Write(ModelReaderWriterOptions options);
    }

    public class EmbeddingConfiguration : IJsonModel<EmbeddingConfiguration>, IPersistableModel<EmbeddingConfiguration> {
        public EmbeddingConfiguration(string modelDeploymentName, string embeddingField);
        public string EmbeddingField { get; set; }
        public string ModelDeploymentName { get; set; }
        protected virtual EmbeddingConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EmbeddingConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EmbeddingConfiguration IJsonModel<EmbeddingConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EmbeddingConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EmbeddingConfiguration IPersistableModel<EmbeddingConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EmbeddingConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EmbeddingConfiguration>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationDataGenerationJob : DataGenerationJob, IJsonModel<EvaluationDataGenerationJob>, IPersistableModel<EvaluationDataGenerationJob> {
        public EvaluationDataGenerationJobOutputConfiguration OutputConfiguration { get; }
        protected override DataGenerationJob JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJob PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationDataGenerationJob IJsonModel<EvaluationDataGenerationJob>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationDataGenerationJob>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationDataGenerationJob IPersistableModel<EvaluationDataGenerationJob>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationDataGenerationJob>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationDataGenerationJob>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationDataGenerationJobInputs : DataGenerationJobInputs, IJsonModel<EvaluationDataGenerationJobInputs>, IPersistableModel<EvaluationDataGenerationJobInputs> {
        public EvaluationDataGenerationJobInputs(string name, IEnumerable<DataGenerationJobSource> sources, DataGenerationJobConfiguration generationConfiguration);
        public EvaluationDataGenerationJobOutputConfiguration OutputConfiguration { get; set; }
        protected override DataGenerationJobInputs JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobInputs PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationDataGenerationJobInputs IJsonModel<EvaluationDataGenerationJobInputs>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationDataGenerationJobInputs>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationDataGenerationJobInputs IPersistableModel<EvaluationDataGenerationJobInputs>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationDataGenerationJobInputs>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationDataGenerationJobInputs>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationDataGenerationJobOutputConfiguration : IJsonModel<EvaluationDataGenerationJobOutputConfiguration>, IPersistableModel<EvaluationDataGenerationJobOutputConfiguration> {
        public EvaluationDataGenerationJobOutputConfiguration();
        public string Description { get; set; }
        public string Name { get; set; }
        public IDictionary<string, string> Tags { get; }
        public DataGenerationJobOutputWriteMode? WriteMode { get; set; }
        protected virtual EvaluationDataGenerationJobOutputConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationDataGenerationJobOutputConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationDataGenerationJobOutputConfiguration IJsonModel<EvaluationDataGenerationJobOutputConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationDataGenerationJobOutputConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationDataGenerationJobOutputConfiguration IPersistableModel<EvaluationDataGenerationJobOutputConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationDataGenerationJobOutputConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationDataGenerationJobOutputConfiguration>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct EvaluationRuleActionType : IEquatable<EvaluationRuleActionType> {
        public EvaluationRuleActionType(string value);
        public static EvaluationRuleActionType ContinuousEvaluation { get; }
        public static EvaluationRuleActionType HumanEvaluationPreview { get; }
        public static bool operator ==(EvaluationRuleActionType left, EvaluationRuleActionType right);
        public static implicit operator EvaluationRuleActionType(string value);
        public static implicit operator EvaluationRuleActionType?(string value);
        public static bool operator !=(EvaluationRuleActionType left, EvaluationRuleActionType right);
        public bool Equals(EvaluationRuleActionType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct EvaluatorType : IEquatable<EvaluatorType> {
        public EvaluatorType(string value);
        public static EvaluatorType BuiltIn { get; }
        public static EvaluatorType Custom { get; }
        public static bool operator ==(EvaluatorType left, EvaluatorType right);
        public static implicit operator EvaluatorType(string value);
        public static implicit operator EvaluatorType?(string value);
        public static bool operator !=(EvaluatorType left, EvaluatorType right);
        public bool Equals(EvaluatorType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class FileDataGenerationJobOutput : DataGenerationJobOutput, IJsonModel<FileDataGenerationJobOutput>, IPersistableModel<FileDataGenerationJobOutput> {
        public string Filename { get; }
        public string Id { get; }
        protected override DataGenerationJobOutput JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobOutput PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        FileDataGenerationJobOutput IJsonModel<FileDataGenerationJobOutput>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<FileDataGenerationJobOutput>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        FileDataGenerationJobOutput IPersistableModel<FileDataGenerationJobOutput>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<FileDataGenerationJobOutput>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<FileDataGenerationJobOutput>.Write(ModelReaderWriterOptions options);
    }

    public class FileDataGenerationJobSource : DataGenerationJobSource, IJsonModel<FileDataGenerationJobSource>, IPersistableModel<FileDataGenerationJobSource> {
        public FileDataGenerationJobSource(string id);
        public string Id { get; set; }
        protected override DataGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        FileDataGenerationJobSource IJsonModel<FileDataGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<FileDataGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        FileDataGenerationJobSource IPersistableModel<FileDataGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<FileDataGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<FileDataGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class FileDataset : AIProjectDataset, IJsonModel<FileDataset>, IPersistableModel<FileDataset> {
        public FileDataset();
        public FileDataset(Uri dataUri);
        protected override AIProjectDataset JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectDataset PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        FileDataset IJsonModel<FileDataset>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<FileDataset>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        FileDataset IPersistableModel<FileDataset>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<FileDataset>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<FileDataset>.Write(ModelReaderWriterOptions options);
    }

    public class FolderDataset : AIProjectDataset, IJsonModel<FolderDataset>, IPersistableModel<FolderDataset> {
        public FolderDataset();
        public FolderDataset(Uri dataUri);
        protected override AIProjectDataset JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectDataset PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        FolderDataset IJsonModel<FolderDataset>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<FolderDataset>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        FolderDataset IPersistableModel<FolderDataset>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<FolderDataset>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<FolderDataset>.Write(ModelReaderWriterOptions options);
    }

    public enum FoundryFeaturesOptInKeys {
        EvaluationsV1Preview = 0,
        SchedulesV1Preview = 1,
        RedTeamsV1Preview = 2,
        InsightsV1Preview = 3,
        MemoryStoresV1Preview = 4,
        AgentInsightsV1Preview = 5,
        RoutinesV2Preview = 6,
        SkillsV1Preview = 7,
        DataGenerationJobsV1Preview = 8,
        ModelsV1Preview = 9,
        ModelRouterControlsV1Preview = 10,
        FinetuningSessionsV1Preview = 11,
    }

    [Experimental("AAIP001")]
    public readonly struct FoundryModelArtifactProfileCategory : IEquatable<FoundryModelArtifactProfileCategory> {
        public FoundryModelArtifactProfileCategory(string value);
        public static FoundryModelArtifactProfileCategory DataOnly { get; }
        public static FoundryModelArtifactProfileCategory RuntimeDependent { get; }
        public static FoundryModelArtifactProfileCategory Unknown { get; }
        public static bool operator ==(FoundryModelArtifactProfileCategory left, FoundryModelArtifactProfileCategory right);
        public static implicit operator FoundryModelArtifactProfileCategory(string value);
        public static implicit operator FoundryModelArtifactProfileCategory?(string value);
        public static bool operator !=(FoundryModelArtifactProfileCategory left, FoundryModelArtifactProfileCategory right);
        public bool Equals(FoundryModelArtifactProfileCategory other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct FoundryModelArtifactProfileSignal : IEquatable<FoundryModelArtifactProfileSignal> {
        public FoundryModelArtifactProfileSignal(string value);
        public static FoundryModelArtifactProfileSignal CustomPythonCode { get; }
        public static FoundryModelArtifactProfileSignal DynamicOps { get; }
        public static FoundryModelArtifactProfileSignal NativeBinary { get; }
        public static FoundryModelArtifactProfileSignal PickleDeserialization { get; }
        public static FoundryModelArtifactProfileSignal UnknownFormat { get; }
        public static bool operator ==(FoundryModelArtifactProfileSignal left, FoundryModelArtifactProfileSignal right);
        public static implicit operator FoundryModelArtifactProfileSignal(string value);
        public static implicit operator FoundryModelArtifactProfileSignal?(string value);
        public static bool operator !=(FoundryModelArtifactProfileSignal left, FoundryModelArtifactProfileSignal right);
        public bool Equals(FoundryModelArtifactProfileSignal other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct FoundryModelSourceType : IEquatable<FoundryModelSourceType> {
        public FoundryModelSourceType(string value);
        public static FoundryModelSourceType LocalUpload { get; }
        public static FoundryModelSourceType TrainingJob { get; }
        public static bool operator ==(FoundryModelSourceType left, FoundryModelSourceType right);
        public static implicit operator FoundryModelSourceType(string value);
        public static implicit operator FoundryModelSourceType?(string value);
        public static bool operator !=(FoundryModelSourceType left, FoundryModelSourceType right);
        public bool Equals(FoundryModelSourceType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class FoundryModelWarning : IJsonModel<FoundryModelWarning>, IPersistableModel<FoundryModelWarning> {
        public FoundryModelWarningCode? Code { get; }
        public string Message { get; }
        protected virtual FoundryModelWarning JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual FoundryModelWarning PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        FoundryModelWarning IJsonModel<FoundryModelWarning>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<FoundryModelWarning>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        FoundryModelWarning IPersistableModel<FoundryModelWarning>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<FoundryModelWarning>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<FoundryModelWarning>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct FoundryModelWarningCode : IEquatable<FoundryModelWarningCode> {
        public FoundryModelWarningCode(string value);
        public static FoundryModelWarningCode RuntimeDependentArtifact { get; }
        public static FoundryModelWarningCode UnclassifiedArtifact { get; }
        public static bool operator ==(FoundryModelWarningCode left, FoundryModelWarningCode right);
        public static implicit operator FoundryModelWarningCode(string value);
        public static implicit operator FoundryModelWarningCode?(string value);
        public static bool operator !=(FoundryModelWarningCode left, FoundryModelWarningCode right);
        public bool Equals(FoundryModelWarningCode other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct FoundryModelWeightType : IEquatable<FoundryModelWeightType> {
        public FoundryModelWeightType(string value);
        public static FoundryModelWeightType DraftModel { get; }
        public static FoundryModelWeightType FullWeight { get; }
        public static FoundryModelWeightType LoRA { get; }
        public static bool operator ==(FoundryModelWeightType left, FoundryModelWeightType right);
        public static implicit operator FoundryModelWeightType(string value);
        public static implicit operator FoundryModelWeightType?(string value);
        public static bool operator !=(FoundryModelWeightType left, FoundryModelWeightType right);
        public bool Equals(FoundryModelWeightType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct GenerationWarningType : IEquatable<GenerationWarningType> {
        public GenerationWarningType(string value);
        public static GenerationWarningType InputQuality { get; }
        public static bool operator ==(GenerationWarningType left, GenerationWarningType right);
        public static implicit operator GenerationWarningType(string value);
        public static implicit operator GenerationWarningType?(string value);
        public static bool operator !=(GenerationWarningType left, GenerationWarningType right);
        public bool Equals(GenerationWarningType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct GitHubIssueEvent : IEquatable<GitHubIssueEvent> {
        public GitHubIssueEvent(string value);
        public static GitHubIssueEvent Closed { get; }
        public static GitHubIssueEvent Opened { get; }
        public static bool operator ==(GitHubIssueEvent left, GitHubIssueEvent right);
        public static implicit operator GitHubIssueEvent(string value);
        public static implicit operator GitHubIssueEvent?(string value);
        public static bool operator !=(GitHubIssueEvent left, GitHubIssueEvent right);
        public bool Equals(GitHubIssueEvent other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class GitHubIssueRoutineTrigger : RoutineTrigger, IJsonModel<GitHubIssueRoutineTrigger>, IPersistableModel<GitHubIssueRoutineTrigger> {
        public GitHubIssueRoutineTrigger(string connectionId, string owner, string repository, GitHubIssueEvent issueEvent);
        public string ConnectionId { get; set; }
        public GitHubIssueEvent IssueEvent { get; set; }
        public string Owner { get; set; }
        public string Repository { get; set; }
        protected override RoutineTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        GitHubIssueRoutineTrigger IJsonModel<GitHubIssueRoutineTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<GitHubIssueRoutineTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        GitHubIssueRoutineTrigger IPersistableModel<GitHubIssueRoutineTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<GitHubIssueRoutineTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<GitHubIssueRoutineTrigger>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class LoraConfig : IJsonModel<LoraConfig>, IPersistableModel<LoraConfig> {
        public LoraConfig();
        public int? Alpha { get; set; }
        public float? Dropout { get; set; }
        public int? Rank { get; set; }
        public IList<string> TargetModules { get; }
        protected virtual LoraConfig JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual LoraConfig PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        LoraConfig IJsonModel<LoraConfig>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<LoraConfig>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        LoraConfig IPersistableModel<LoraConfig>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<LoraConfig>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<LoraConfig>.Write(ModelReaderWriterOptions options);
    }

    public class ManagedAzureAISearchIndex : AIProjectIndex, IJsonModel<ManagedAzureAISearchIndex>, IPersistableModel<ManagedAzureAISearchIndex> {
        public ManagedAzureAISearchIndex();
        public ManagedAzureAISearchIndex(string vectorStoreId);
        public string VectorStoreId { get; set; }
        protected override AIProjectIndex JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectIndex PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ManagedAzureAISearchIndex IJsonModel<ManagedAzureAISearchIndex>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ManagedAzureAISearchIndex>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ManagedAzureAISearchIndex IPersistableModel<ManagedAzureAISearchIndex>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ManagedAzureAISearchIndex>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ManagedAzureAISearchIndex>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ModelCredentialContent : IJsonModel<ModelCredentialContent>, IPersistableModel<ModelCredentialContent> {
        public ModelCredentialContent(Uri blobUri);
        public Uri BlobUri { get; }
        public static implicit operator BinaryContent(ModelCredentialContent modelCredentialContent);
        protected virtual ModelCredentialContent JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelCredentialContent PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelCredentialContent IJsonModel<ModelCredentialContent>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelCredentialContent>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelCredentialContent IPersistableModel<ModelCredentialContent>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelCredentialContent>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelCredentialContent>.Write(ModelReaderWriterOptions options);
    }

    public class ModelDeployment : AIProjectDeployment, IJsonModel<ModelDeployment>, IPersistableModel<ModelDeployment> {
        public IReadOnlyDictionary<string, string> Capabilities { get; }
        public string ConnectionName { get; }
        public string ModelName { get; }
        public string ModelPublisher { get; }
        public string ModelVersion { get; }
        public ModelDeploymentSku Sku { get; }
        protected override AIProjectDeployment JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectDeployment PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelDeployment IJsonModel<ModelDeployment>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelDeployment>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelDeployment IPersistableModel<ModelDeployment>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelDeployment>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelDeployment>.Write(ModelReaderWriterOptions options);
    }

    public class ModelDeploymentSku : IJsonModel<ModelDeploymentSku>, IPersistableModel<ModelDeploymentSku> {
        public long Capacity { get; }
        public string Family { get; }
        public string Name { get; }
        public string Size { get; }
        public string Tier { get; }
        protected virtual ModelDeploymentSku JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelDeploymentSku PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelDeploymentSku IJsonModel<ModelDeploymentSku>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelDeploymentSku>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelDeploymentSku IPersistableModel<ModelDeploymentSku>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelDeploymentSku>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelDeploymentSku>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ModelPendingUploadContent : IJsonModel<ModelPendingUploadContent>, IPersistableModel<ModelPendingUploadContent> {
        public ModelPendingUploadContent();
        public string ConnectionName { get; set; }
        public string PendingUploadId { get; set; }
        public static implicit operator BinaryContent(ModelPendingUploadContent modelPendingUploadContent);
        protected virtual ModelPendingUploadContent JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelPendingUploadContent PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelPendingUploadContent IJsonModel<ModelPendingUploadContent>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelPendingUploadContent>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelPendingUploadContent IPersistableModel<ModelPendingUploadContent>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelPendingUploadContent>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelPendingUploadContent>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ModelPendingUploadResult : IJsonModel<ModelPendingUploadResult>, IPersistableModel<ModelPendingUploadResult> {
        public AIProjectBlobReference BlobReference { get; }
        public string PendingUploadId { get; }
        public PendingUploadType PendingUploadType { get; }
        public string Version { get; }
        public static explicit operator ModelPendingUploadResult(ClientResult result);
        protected virtual ModelPendingUploadResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelPendingUploadResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelPendingUploadResult IJsonModel<ModelPendingUploadResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelPendingUploadResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelPendingUploadResult IPersistableModel<ModelPendingUploadResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelPendingUploadResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelPendingUploadResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ModelSourceData : IJsonModel<ModelSourceData>, IPersistableModel<ModelSourceData> {
        public ModelSourceData();
        public string JobId { get; set; }
        public FoundryModelSourceType? SourceType { get; set; }
        protected virtual ModelSourceData JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelSourceData PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelSourceData IJsonModel<ModelSourceData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelSourceData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelSourceData IPersistableModel<ModelSourceData>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelSourceData>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelSourceData>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ModelVersion : IJsonModel<ModelVersion>, IPersistableModel<ModelVersion> {
        public ModelVersion(Uri blobUri);
        public ArtifactProfile ArtifactProfile { get; }
        public string BaseModel { get; set; }
        public Uri BlobUri { get; set; }
        public string Description { get; set; }
        public string Id { get; }
        public LoraConfig LoraConfig { get; set; }
        public string Name { get; }
        public ModelSourceData Source { get; set; }
        public IDictionary<string, string> Tags { get; }
        public string Version { get; }
        public IReadOnlyList<FoundryModelWarning> Warnings { get; }
        public FoundryModelWeightType? WeightType { get; set; }
        public static explicit operator ModelVersion(ClientResult result);
        public static implicit operator BinaryContent(ModelVersion modelVersion);
        protected virtual ModelVersion JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelVersion PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelVersion IJsonModel<ModelVersion>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelVersion>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelVersion IPersistableModel<ModelVersion>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelVersion>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelVersion>.Write(ModelReaderWriterOptions options);
    }

    public class NoAuthenticationCredentials : AIProjectConnectionBaseCredential, IJsonModel<NoAuthenticationCredentials>, IPersistableModel<NoAuthenticationCredentials> {
        protected override AIProjectConnectionBaseCredential JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override AIProjectConnectionBaseCredential PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        NoAuthenticationCredentials IJsonModel<NoAuthenticationCredentials>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<NoAuthenticationCredentials>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        NoAuthenticationCredentials IPersistableModel<NoAuthenticationCredentials>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<NoAuthenticationCredentials>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<NoAuthenticationCredentials>.Write(ModelReaderWriterOptions options);
    }

    public class PendingUploadConfiguration : IJsonModel<PendingUploadConfiguration>, IPersistableModel<PendingUploadConfiguration> {
        public PendingUploadConfiguration();
        public string ConnectionName { get; set; }
        public string PendingUploadId { get; set; }
        public PendingUploadType PendingUploadType { get; }
        public static implicit operator BinaryContent(PendingUploadConfiguration pendingUploadConfiguration);
        protected virtual PendingUploadConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual PendingUploadConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        PendingUploadConfiguration IJsonModel<PendingUploadConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<PendingUploadConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        PendingUploadConfiguration IPersistableModel<PendingUploadConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<PendingUploadConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<PendingUploadConfiguration>.Write(ModelReaderWriterOptions options);
    }

    public class PendingUploadResult : IJsonModel<PendingUploadResult>, IPersistableModel<PendingUploadResult> {
        public AIProjectBlobReference BlobReference { get; }
        public string PendingUploadId { get; }
        public PendingUploadType PendingUploadType { get; }
        public string Version { get; }
        public static explicit operator PendingUploadResult(ClientResult result);
        protected virtual PendingUploadResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual PendingUploadResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        PendingUploadResult IJsonModel<PendingUploadResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<PendingUploadResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        PendingUploadResult IPersistableModel<PendingUploadResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<PendingUploadResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<PendingUploadResult>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct PendingUploadType : IEquatable<PendingUploadType> {
        public PendingUploadType(string value);
        public static PendingUploadType BlobReference { get; }
        public static PendingUploadType None { get; }
        public static PendingUploadType TemporaryBlobReference { get; }
        public static bool operator ==(PendingUploadType left, PendingUploadType right);
        public static implicit operator PendingUploadType(string value);
        public static implicit operator PendingUploadType?(string value);
        public static bool operator !=(PendingUploadType left, PendingUploadType right);
        public bool Equals(PendingUploadType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class ProceduralMemoryItem : MemoryItem, IJsonModel<ProceduralMemoryItem>, IPersistableModel<ProceduralMemoryItem> {
        protected override MemoryItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override MemoryItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ProceduralMemoryItem IJsonModel<ProceduralMemoryItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ProceduralMemoryItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ProceduralMemoryItem IPersistableModel<ProceduralMemoryItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ProceduralMemoryItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ProceduralMemoryItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ProjectSchedules {
        protected ProjectSchedules();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateOrUpdate(string id, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<ProjectsSchedule> CreateOrUpdate(string id, ProjectsSchedule resource, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateOrUpdateAsync(string id, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<ProjectsSchedule>> CreateOrUpdateAsync(string id, ProjectsSchedule resource, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string id, RequestOptions options);
        public virtual ClientResult Delete(string id, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string id, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string id, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string id, RequestOptions options);
        public virtual ClientResult<ProjectsSchedule> Get(string id, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetAll(string type, bool? enabled, RequestOptions options);
        public virtual CollectionResult<ProjectsSchedule> GetAll(ScheduleTaskType? type = null, bool? enabled = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetAllAsync(string type, bool? enabled, RequestOptions options);
        public virtual AsyncCollectionResult<ProjectsSchedule> GetAllAsync(ScheduleTaskType? type = null, bool? enabled = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string id, RequestOptions options);
        public virtual Task<ClientResult<ProjectsSchedule>> GetAsync(string id, CancellationToken cancellationToken = default);
        public virtual ClientResult GetRun(string scheduleId, string runId, RequestOptions options);
        public virtual ClientResult<ScheduleRun> GetRun(string scheduleId, string runId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetRunAsync(string scheduleId, string runId, RequestOptions options);
        public virtual Task<ClientResult<ScheduleRun>> GetRunAsync(string scheduleId, string runId, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetRuns(string id, string type, bool? enabled, RequestOptions options);
        public virtual CollectionResult<ScheduleRun> GetRuns(string id, ScheduleTaskType? type = null, bool? enabled = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetRunsAsync(string id, string type, bool? enabled, RequestOptions options);
        public virtual AsyncCollectionResult<ScheduleRun> GetRunsAsync(string id, ScheduleTaskType? type = null, bool? enabled = null, CancellationToken cancellationToken = default);
    }

    public readonly struct ProjectsJobStatus : IEquatable<ProjectsJobStatus> {
        public ProjectsJobStatus(string value);
        public static ProjectsJobStatus Cancelled { get; }
        public static ProjectsJobStatus Failed { get; }
        public static ProjectsJobStatus InProgress { get; }
        public static ProjectsJobStatus Queued { get; }
        public static ProjectsJobStatus Succeeded { get; }
        public static bool operator ==(ProjectsJobStatus left, ProjectsJobStatus right);
        public static implicit operator ProjectsJobStatus(string value);
        public static implicit operator ProjectsJobStatus?(string value);
        public static bool operator !=(ProjectsJobStatus left, ProjectsJobStatus right);
        public bool Equals(ProjectsJobStatus other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP002")]
    public class ProjectsRealtimeClient : RealtimeClient {
        protected ProjectsRealtimeClient();
        public override Task<RealtimeSessionClient> StartSessionAsync(string model, string intent, RealtimeSessionClientOptions options = null, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP002")]
    public class ProjectsRealtimeSessionClient : RealtimeSessionClient {
        protected ProjectsRealtimeSessionClient();
        protected override Task ConnectAsync(string queryString = null, IDictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP002")]
    public class ProjectsRealtimeSessionClientOptions : RealtimeSessionClientOptions {
        public ProjectsRealtimeSessionClientOptions();
        public VoiceAgentTransport? Transport { get; set; }
    }

    [Experimental("AAIP001")]
    public class ProjectsRoutine : IJsonModel<ProjectsRoutine>, IPersistableModel<ProjectsRoutine> {
        public RoutineAction Action { get; }
        public DateTimeOffset? CreatedOn { get; }
        public string Description { get; }
        public bool IsEnabled { get; }
        public string Name { get; }
        public IDictionary<string, RoutineTrigger> Triggers { get; }
        public DateTimeOffset? UpdatedOn { get; }
        public static explicit operator ProjectsRoutine(ClientResult result);
        protected virtual ProjectsRoutine JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ProjectsRoutine PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ProjectsRoutine IJsonModel<ProjectsRoutine>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ProjectsRoutine>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ProjectsRoutine IPersistableModel<ProjectsRoutine>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ProjectsRoutine>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ProjectsRoutine>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ProjectsRoutineOptions {
        public ProjectsRoutineOptions(RoutineAction action, string description = null, bool? enabled = null);
        public RoutineAction Action { get; }
        public string Description { get; }
        public bool? IsEnabled { get; }
        public Dictionary<string, RoutineTrigger> Triggers { get; }
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownScheduleTask))]
    public abstract class ProjectsScheduleTask : IJsonModel<ProjectsScheduleTask>, IPersistableModel<ProjectsScheduleTask> {
        public IDictionary<string, string> Configuration { get; }
        protected virtual ProjectsScheduleTask JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ProjectsScheduleTask PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ProjectsScheduleTask IJsonModel<ProjectsScheduleTask>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ProjectsScheduleTask>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ProjectsScheduleTask IPersistableModel<ProjectsScheduleTask>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ProjectsScheduleTask>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ProjectsScheduleTask>.Write(ModelReaderWriterOptions options);
    }

    public class PromptDataGenerationJobSource : DataGenerationJobSource, IJsonModel<PromptDataGenerationJobSource>, IPersistableModel<PromptDataGenerationJobSource> {
        public PromptDataGenerationJobSource(string prompt);
        public override string Description { get; set; }
        public string Prompt { get; set; }
        protected override DataGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        PromptDataGenerationJobSource IJsonModel<PromptDataGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<PromptDataGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        PromptDataGenerationJobSource IPersistableModel<PromptDataGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<PromptDataGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<PromptDataGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class PromptEvaluatorGenerationJobSource : EvaluatorGenerationJobSource, IJsonModel<PromptEvaluatorGenerationJobSource>, IPersistableModel<PromptEvaluatorGenerationJobSource> {
        public PromptEvaluatorGenerationJobSource(string prompt);
        public string Description { get; set; }
        public string Prompt { get; set; }
        protected override EvaluatorGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        PromptEvaluatorGenerationJobSource IJsonModel<PromptEvaluatorGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<PromptEvaluatorGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        PromptEvaluatorGenerationJobSource IPersistableModel<PromptEvaluatorGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<PromptEvaluatorGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<PromptEvaluatorGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ReinforcementFineTuningDataGenerationJob : DataGenerationJob, IJsonModel<ReinforcementFineTuningDataGenerationJob>, IPersistableModel<ReinforcementFineTuningDataGenerationJob> {
        public ReinforcementFineTuningDataGenerationJobOutputConfiguration OutputConfiguration { get; }
        protected override DataGenerationJob JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJob PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJob IJsonModel<ReinforcementFineTuningDataGenerationJob>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ReinforcementFineTuningDataGenerationJob>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJob IPersistableModel<ReinforcementFineTuningDataGenerationJob>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ReinforcementFineTuningDataGenerationJob>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ReinforcementFineTuningDataGenerationJob>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ReinforcementFineTuningDataGenerationJobInputs : DataGenerationJobInputs, IJsonModel<ReinforcementFineTuningDataGenerationJobInputs>, IPersistableModel<ReinforcementFineTuningDataGenerationJobInputs> {
        public ReinforcementFineTuningDataGenerationJobInputs(string name, IEnumerable<DataGenerationJobSource> sources, DataGenerationJobConfiguration generationConfiguration);
        public ReinforcementFineTuningDataGenerationJobOutputConfiguration OutputConfiguration { get; set; }
        protected override DataGenerationJobInputs JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobInputs PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJobInputs IJsonModel<ReinforcementFineTuningDataGenerationJobInputs>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ReinforcementFineTuningDataGenerationJobInputs>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJobInputs IPersistableModel<ReinforcementFineTuningDataGenerationJobInputs>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ReinforcementFineTuningDataGenerationJobInputs>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ReinforcementFineTuningDataGenerationJobInputs>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ReinforcementFineTuningDataGenerationJobOutputConfiguration : IJsonModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>, IPersistableModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration> {
        public ReinforcementFineTuningDataGenerationJobOutputConfiguration(string name);
        public string MergeFileId { get; set; }
        public string Name { get; set; }
        public DataGenerationJobOutputWriteMode? WriteMode { get; set; }
        protected virtual ReinforcementFineTuningDataGenerationJobOutputConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ReinforcementFineTuningDataGenerationJobOutputConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJobOutputConfiguration IJsonModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ReinforcementFineTuningDataGenerationJobOutputConfiguration IPersistableModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ReinforcementFineTuningDataGenerationJobOutputConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownRoutineAction))]
    public abstract class RoutineAction : IJsonModel<RoutineAction>, IPersistableModel<RoutineAction> {
        protected virtual RoutineAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RoutineAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RoutineAction IJsonModel<RoutineAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RoutineAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RoutineAction IPersistableModel<RoutineAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RoutineAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RoutineAction>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct RoutineActionKind : IEquatable<RoutineActionKind> {
        public RoutineActionKind(string value);
        public static RoutineActionKind InvokeAgentInvocationsApi { get; }
        public static RoutineActionKind InvokeAgentResponsesApi { get; }
        public static bool operator ==(RoutineActionKind left, RoutineActionKind right);
        public static implicit operator RoutineActionKind(string value);
        public static implicit operator RoutineActionKind?(string value);
        public static bool operator !=(RoutineActionKind left, RoutineActionKind right);
        public bool Equals(RoutineActionKind other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct RoutineAttemptSource : IEquatable<RoutineAttemptSource> {
        public RoutineAttemptSource(string value);
        public static RoutineAttemptSource EventFire { get; }
        public static RoutineAttemptSource ManualDispatch { get; }
        public static RoutineAttemptSource QueuedDispatch { get; }
        public static RoutineAttemptSource ScheduleDelivery { get; }
        public static RoutineAttemptSource TimerDelivery { get; }
        public static bool operator ==(RoutineAttemptSource left, RoutineAttemptSource right);
        public static implicit operator RoutineAttemptSource(string value);
        public static implicit operator RoutineAttemptSource?(string value);
        public static bool operator !=(RoutineAttemptSource left, RoutineAttemptSource right);
        public bool Equals(RoutineAttemptSource other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownRoutineDispatchPayload))]
    public abstract class RoutineDispatchPayload : IJsonModel<RoutineDispatchPayload>, IPersistableModel<RoutineDispatchPayload> {
        protected virtual RoutineDispatchPayload JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RoutineDispatchPayload PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RoutineDispatchPayload IJsonModel<RoutineDispatchPayload>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RoutineDispatchPayload>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RoutineDispatchPayload IPersistableModel<RoutineDispatchPayload>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RoutineDispatchPayload>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RoutineDispatchPayload>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class RoutineRun : IJsonModel<RoutineRun>, IPersistableModel<RoutineRun> {
        public string ActionCorrelationId { get; }
        public RoutineActionKind? ActionType { get; }
        public string AgentEndpointId { get; }
        public string AgentId { get; }
        public RoutineAttemptSource? AttemptSource { get; }
        public string ConversationId { get; }
        public string DispatchId { get; }
        public DateTimeOffset? EndedOn { get; }
        public string ErrorMessage { get; }
        public int? ErrorStatusCode { get; }
        public string ErrorType { get; }
        public string Id { get; }
        public RoutineRunPhase? Phase { get; }
        public string ResponseId { get; }
        public DateTimeOffset? ScheduledFireOn { get; }
        public string SessionId { get; }
        public DateTimeOffset? StartedOn { get; }
        public string Status { get; }
        public string TaskId { get; }
        public DateTimeOffset? TriggeredOn { get; }
        public IDictionary<string, BinaryData> TriggerEventPayload { get; }
        public string TriggerName { get; }
        public RoutineTriggerKind? TriggerType { get; }
        protected virtual RoutineRun JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RoutineRun PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RoutineRun IJsonModel<RoutineRun>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RoutineRun>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RoutineRun IPersistableModel<RoutineRun>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RoutineRun>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RoutineRun>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct RoutineRunPhase : IEquatable<RoutineRunPhase> {
        public RoutineRunPhase(string value);
        public static RoutineRunPhase Completed { get; }
        public static RoutineRunPhase Dispatching { get; }
        public static RoutineRunPhase Failed { get; }
        public static RoutineRunPhase Queued { get; }
        public static bool operator ==(RoutineRunPhase left, RoutineRunPhase right);
        public static implicit operator RoutineRunPhase(string value);
        public static implicit operator RoutineRunPhase?(string value);
        public static bool operator !=(RoutineRunPhase left, RoutineRunPhase right);
        public bool Equals(RoutineRunPhase other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownRoutineTrigger))]
    public abstract class RoutineTrigger : IJsonModel<RoutineTrigger>, IPersistableModel<RoutineTrigger> {
        protected virtual RoutineTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RoutineTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RoutineTrigger IJsonModel<RoutineTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RoutineTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RoutineTrigger IPersistableModel<RoutineTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RoutineTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RoutineTrigger>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct RoutineTriggerKind : IEquatable<RoutineTriggerKind> {
        public RoutineTriggerKind(string value);
        public static RoutineTriggerKind Custom { get; }
        public static RoutineTriggerKind GithubIssue { get; }
        public static RoutineTriggerKind Schedule { get; }
        public static RoutineTriggerKind Timer { get; }
        public static bool operator ==(RoutineTriggerKind left, RoutineTriggerKind right);
        public static implicit operator RoutineTriggerKind(string value);
        public static implicit operator RoutineTriggerKind?(string value);
        public static bool operator !=(RoutineTriggerKind left, RoutineTriggerKind right);
        public bool Equals(RoutineTriggerKind other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class RubricBasedEvaluatorDefinition : EvaluatorDefinition, IJsonModel<RubricBasedEvaluatorDefinition>, IPersistableModel<RubricBasedEvaluatorDefinition> {
        public RubricBasedEvaluatorDefinition(IEnumerable<EvaluationsDimension> dimensions);
        public IList<EvaluationsDimension> Dimensions { get; }
        public float? PassThreshold { get; set; }
        protected override EvaluatorDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RubricBasedEvaluatorDefinition IJsonModel<RubricBasedEvaluatorDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RubricBasedEvaluatorDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RubricBasedEvaluatorDefinition IPersistableModel<RubricBasedEvaluatorDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RubricBasedEvaluatorDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RubricBasedEvaluatorDefinition>.Write(ModelReaderWriterOptions options);
    }

    public class RubricGenerationInputQualityWarning : IJsonModel<RubricGenerationInputQualityWarning>, IPersistableModel<RubricGenerationInputQualityWarning> {
        public RubricGenerationInputQualityWarningCode Code { get; }
        public string Message { get; }
        public RubricGenerationInputQualityWarningSeverity Severity { get; }
        public RubricGenerationInputQualityWarningSource Source { get; }
        public int? SourceIndex { get; }
        protected virtual RubricGenerationInputQualityWarning JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RubricGenerationInputQualityWarning PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RubricGenerationInputQualityWarning IJsonModel<RubricGenerationInputQualityWarning>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RubricGenerationInputQualityWarning>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RubricGenerationInputQualityWarning IPersistableModel<RubricGenerationInputQualityWarning>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RubricGenerationInputQualityWarning>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RubricGenerationInputQualityWarning>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct RubricGenerationInputQualityWarningCode : IEquatable<RubricGenerationInputQualityWarningCode> {
        public RubricGenerationInputQualityWarningCode(string value);
        public static RubricGenerationInputQualityWarningCode EmptyAgentInstructions { get; }
        public static RubricGenerationInputQualityWarningCode EmptyDatasetContent { get; }
        public static RubricGenerationInputQualityWarningCode EmptyPrompt { get; }
        public static RubricGenerationInputQualityWarningCode InsufficientTotalInput { get; }
        public static RubricGenerationInputQualityWarningCode LowTraceCount { get; }
        public static RubricGenerationInputQualityWarningCode ShortAgentInstructions { get; }
        public static RubricGenerationInputQualityWarningCode ShortDatasetContent { get; }
        public static RubricGenerationInputQualityWarningCode ShortPrompt { get; }
        public static bool operator ==(RubricGenerationInputQualityWarningCode left, RubricGenerationInputQualityWarningCode right);
        public static implicit operator RubricGenerationInputQualityWarningCode(string value);
        public static implicit operator RubricGenerationInputQualityWarningCode?(string value);
        public static bool operator !=(RubricGenerationInputQualityWarningCode left, RubricGenerationInputQualityWarningCode right);
        public bool Equals(RubricGenerationInputQualityWarningCode other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct RubricGenerationInputQualityWarningSeverity : IEquatable<RubricGenerationInputQualityWarningSeverity> {
        public RubricGenerationInputQualityWarningSeverity(string value);
        public static RubricGenerationInputQualityWarningSeverity Warning { get; }
        public static bool operator ==(RubricGenerationInputQualityWarningSeverity left, RubricGenerationInputQualityWarningSeverity right);
        public static implicit operator RubricGenerationInputQualityWarningSeverity(string value);
        public static implicit operator RubricGenerationInputQualityWarningSeverity?(string value);
        public static bool operator !=(RubricGenerationInputQualityWarningSeverity left, RubricGenerationInputQualityWarningSeverity right);
        public bool Equals(RubricGenerationInputQualityWarningSeverity other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct RubricGenerationInputQualityWarningSource : IEquatable<RubricGenerationInputQualityWarningSource> {
        public RubricGenerationInputQualityWarningSource(string value);
        public static RubricGenerationInputQualityWarningSource Agent { get; }
        public static RubricGenerationInputQualityWarningSource Aggregate { get; }
        public static RubricGenerationInputQualityWarningSource Dataset { get; }
        public static RubricGenerationInputQualityWarningSource Prompt { get; }
        public static bool operator ==(RubricGenerationInputQualityWarningSource left, RubricGenerationInputQualityWarningSource right);
        public static implicit operator RubricGenerationInputQualityWarningSource(string value);
        public static implicit operator RubricGenerationInputQualityWarningSource?(string value);
        public static bool operator !=(RubricGenerationInputQualityWarningSource left, RubricGenerationInputQualityWarningSource right);
        public bool Equals(RubricGenerationInputQualityWarningSource other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class ScheduleRoutineTrigger : RoutineTrigger, IJsonModel<ScheduleRoutineTrigger>, IPersistableModel<ScheduleRoutineTrigger> {
        public ScheduleRoutineTrigger(string cronExpression, string timeZone);
        public string CronExpression { get; set; }
        public string TimeZone { get; set; }
        protected override RoutineTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ScheduleRoutineTrigger IJsonModel<ScheduleRoutineTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ScheduleRoutineTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ScheduleRoutineTrigger IPersistableModel<ScheduleRoutineTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ScheduleRoutineTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ScheduleRoutineTrigger>.Write(ModelReaderWriterOptions options);
    }

    public class SimpleQnADataGenerationJobConfiguration : DataGenerationJobConfiguration, IJsonModel<SimpleQnADataGenerationJobConfiguration>, IPersistableModel<SimpleQnADataGenerationJobConfiguration> {
        public SimpleQnADataGenerationJobConfiguration(int maxSamples);
        public int MaxSamples { get; set; }
        [Experimental("AAIP001")]
        public IList<SimpleQnAFineTuningQuestionType> QuestionTypes { get; }
        protected override DataGenerationJobConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        SimpleQnADataGenerationJobConfiguration IJsonModel<SimpleQnADataGenerationJobConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<SimpleQnADataGenerationJobConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        SimpleQnADataGenerationJobConfiguration IPersistableModel<SimpleQnADataGenerationJobConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<SimpleQnADataGenerationJobConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<SimpleQnADataGenerationJobConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct SimpleQnAFineTuningQuestionType : IEquatable<SimpleQnAFineTuningQuestionType> {
        public SimpleQnAFineTuningQuestionType(string value);
        public static SimpleQnAFineTuningQuestionType LongAnswer { get; }
        public static SimpleQnAFineTuningQuestionType ShortAnswer { get; }
        public static bool operator ==(SimpleQnAFineTuningQuestionType left, SimpleQnAFineTuningQuestionType right);
        public static implicit operator SimpleQnAFineTuningQuestionType(string value);
        public static implicit operator SimpleQnAFineTuningQuestionType?(string value);
        public static bool operator !=(SimpleQnAFineTuningQuestionType left, SimpleQnAFineTuningQuestionType right);
        public bool Equals(SimpleQnAFineTuningQuestionType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class SimulationSeedDataGenerationJobConfiguration : DataGenerationJobConfiguration, IJsonModel<SimulationSeedDataGenerationJobConfiguration>, IPersistableModel<SimulationSeedDataGenerationJobConfiguration> {
        public SimulationSeedDataGenerationJobConfiguration(int maxSamples);
        public int MaxSamples { get; set; }
        protected override DataGenerationJobConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        SimulationSeedDataGenerationJobConfiguration IJsonModel<SimulationSeedDataGenerationJobConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<SimulationSeedDataGenerationJobConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        SimulationSeedDataGenerationJobConfiguration IPersistableModel<SimulationSeedDataGenerationJobConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<SimulationSeedDataGenerationJobConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<SimulationSeedDataGenerationJobConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class SupervisedFineTuningDataGenerationJob : DataGenerationJob, IJsonModel<SupervisedFineTuningDataGenerationJob>, IPersistableModel<SupervisedFineTuningDataGenerationJob> {
        public SupervisedFineTuningDataGenerationJobOutputConfiguration OutputConfiguration { get; }
        protected override DataGenerationJob JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJob PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJob IJsonModel<SupervisedFineTuningDataGenerationJob>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<SupervisedFineTuningDataGenerationJob>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJob IPersistableModel<SupervisedFineTuningDataGenerationJob>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<SupervisedFineTuningDataGenerationJob>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<SupervisedFineTuningDataGenerationJob>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class SupervisedFineTuningDataGenerationJobInputs : DataGenerationJobInputs, IJsonModel<SupervisedFineTuningDataGenerationJobInputs>, IPersistableModel<SupervisedFineTuningDataGenerationJobInputs> {
        public SupervisedFineTuningDataGenerationJobInputs(string name, IEnumerable<DataGenerationJobSource> sources, DataGenerationJobConfiguration generationConfiguration);
        public SupervisedFineTuningDataGenerationJobOutputConfiguration OutputConfiguration { get; set; }
        protected override DataGenerationJobInputs JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobInputs PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJobInputs IJsonModel<SupervisedFineTuningDataGenerationJobInputs>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<SupervisedFineTuningDataGenerationJobInputs>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJobInputs IPersistableModel<SupervisedFineTuningDataGenerationJobInputs>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<SupervisedFineTuningDataGenerationJobInputs>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<SupervisedFineTuningDataGenerationJobInputs>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class SupervisedFineTuningDataGenerationJobOutputConfiguration : IJsonModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>, IPersistableModel<SupervisedFineTuningDataGenerationJobOutputConfiguration> {
        public SupervisedFineTuningDataGenerationJobOutputConfiguration(string name);
        public string MergeFileId { get; set; }
        public string Name { get; set; }
        public DataGenerationJobOutputWriteMode? WriteMode { get; set; }
        protected virtual SupervisedFineTuningDataGenerationJobOutputConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual SupervisedFineTuningDataGenerationJobOutputConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJobOutputConfiguration IJsonModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        SupervisedFineTuningDataGenerationJobOutputConfiguration IPersistableModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<SupervisedFineTuningDataGenerationJobOutputConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class TimerRoutineTrigger : RoutineTrigger, IJsonModel<TimerRoutineTrigger>, IPersistableModel<TimerRoutineTrigger> {
        public TimerRoutineTrigger();
        public DateTimeOffset? At { get; set; }
        protected override RoutineTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RoutineTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TimerRoutineTrigger IJsonModel<TimerRoutineTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TimerRoutineTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TimerRoutineTrigger IPersistableModel<TimerRoutineTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TimerRoutineTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TimerRoutineTrigger>.Write(ModelReaderWriterOptions options);
    }

    public class ToolDescription : IJsonModel<ToolDescription>, IPersistableModel<ToolDescription> {
        public ToolDescription();
        public string Description { get; set; }
        public string Name { get; set; }
        protected virtual ToolDescription JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ToolDescription PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ToolDescription IJsonModel<ToolDescription>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ToolDescription>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ToolDescription IPersistableModel<ToolDescription>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ToolDescription>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ToolDescription>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ToolUseFineTuningDataGenerationJobConfiguration : DataGenerationJobConfiguration, IJsonModel<ToolUseFineTuningDataGenerationJobConfiguration>, IPersistableModel<ToolUseFineTuningDataGenerationJobConfiguration> {
        public ToolUseFineTuningDataGenerationJobConfiguration(int maxSamples);
        public int MaxSamples { get; set; }
        protected override DataGenerationJobConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ToolUseFineTuningDataGenerationJobConfiguration IJsonModel<ToolUseFineTuningDataGenerationJobConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ToolUseFineTuningDataGenerationJobConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ToolUseFineTuningDataGenerationJobConfiguration IPersistableModel<ToolUseFineTuningDataGenerationJobConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ToolUseFineTuningDataGenerationJobConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ToolUseFineTuningDataGenerationJobConfiguration>.Write(ModelReaderWriterOptions options);
    }

    public class TracesDataGenerationJobConfiguration : DataGenerationJobConfiguration, IJsonModel<TracesDataGenerationJobConfiguration>, IPersistableModel<TracesDataGenerationJobConfiguration> {
        public TracesDataGenerationJobConfiguration();
        public int? MaxSamples { get; set; }
        public bool? RedactPrivateContent { get; set; }
        protected override DataGenerationJobConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TracesDataGenerationJobConfiguration IJsonModel<TracesDataGenerationJobConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TracesDataGenerationJobConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TracesDataGenerationJobConfiguration IPersistableModel<TracesDataGenerationJobConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TracesDataGenerationJobConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TracesDataGenerationJobConfiguration>.Write(ModelReaderWriterOptions options);
    }

    public class TracesDataGenerationJobSource : DataGenerationJobSource, IJsonModel<TracesDataGenerationJobSource>, IPersistableModel<TracesDataGenerationJobSource> {
        public TracesDataGenerationJobSource(DateTimeOffset startsOn);
        public string AgentId { get; set; }
        public string AgentName { get; set; }
        public string AgentVersion { get; set; }
        public override string Description { get; set; }
        public DateTimeOffset? EndsOn { get; set; }
        public DateTimeOffset StartsOn { get; set; }
        public IList<string> TraceIds { get; }
        protected override DataGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override DataGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TracesDataGenerationJobSource IJsonModel<TracesDataGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TracesDataGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TracesDataGenerationJobSource IPersistableModel<TracesDataGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TracesDataGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TracesDataGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class TracesEvaluatorGenerationJobSource : EvaluatorGenerationJobSource, IJsonModel<TracesEvaluatorGenerationJobSource>, IPersistableModel<TracesEvaluatorGenerationJobSource> {
        public TracesEvaluatorGenerationJobSource(DateTimeOffset startsOn);
        public string AgentId { get; set; }
        public string AgentName { get; set; }
        public string AgentVersion { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? EndsOn { get; set; }
        public DateTimeOffset StartsOn { get; set; }
        protected override EvaluatorGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TracesEvaluatorGenerationJobSource IJsonModel<TracesEvaluatorGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TracesEvaluatorGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TracesEvaluatorGenerationJobSource IPersistableModel<TracesEvaluatorGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TracesEvaluatorGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TracesEvaluatorGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct TreatmentEffectType : IEquatable<TreatmentEffectType> {
        public TreatmentEffectType(string value);
        public static TreatmentEffectType Changed { get; }
        public static TreatmentEffectType Degraded { get; }
        public static TreatmentEffectType Improved { get; }
        public static TreatmentEffectType Inconclusive { get; }
        public static TreatmentEffectType TooFewSamples { get; }
        public static bool operator ==(TreatmentEffectType left, TreatmentEffectType right);
        public static implicit operator TreatmentEffectType(string value);
        public static implicit operator TreatmentEffectType?(string value);
        public static bool operator !=(TreatmentEffectType left, TreatmentEffectType right);
        public bool Equals(TreatmentEffectType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class UpdateModelVersionOptions : IJsonModel<UpdateModelVersionOptions>, IPersistableModel<UpdateModelVersionOptions> {
        public UpdateModelVersionOptions();
        public string Description { get; set; }
        public IDictionary<string, string> Tags { get; }
        protected virtual UpdateModelVersionOptions JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual UpdateModelVersionOptions PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        UpdateModelVersionOptions IJsonModel<UpdateModelVersionOptions>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<UpdateModelVersionOptions>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        UpdateModelVersionOptions IPersistableModel<UpdateModelVersionOptions>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<UpdateModelVersionOptions>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<UpdateModelVersionOptions>.Write(ModelReaderWriterOptions options);
    }

}

namespace Azure.AI.Projects.Evaluation {
    [Experimental("AAIP001")]
    public class AgentClusterInsightRequest : InsightRequest, IJsonModel<AgentClusterInsightRequest>, IPersistableModel<AgentClusterInsightRequest> {
        public AgentClusterInsightRequest(string agentName);
        public string AgentName { get; set; }
        public InsightModelConfiguration ModelConfiguration { get; set; }
        protected override InsightRequest JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightRequest PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentClusterInsightRequest IJsonModel<AgentClusterInsightRequest>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentClusterInsightRequest>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentClusterInsightRequest IPersistableModel<AgentClusterInsightRequest>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentClusterInsightRequest>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentClusterInsightRequest>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentClusterInsightResult : InsightResult, IJsonModel<AgentClusterInsightResult>, IPersistableModel<AgentClusterInsightResult> {
        public ClusterInsightResult ClusterInsight { get; }
        protected override InsightResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentClusterInsightResult IJsonModel<AgentClusterInsightResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentClusterInsightResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentClusterInsightResult IPersistableModel<AgentClusterInsightResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentClusterInsightResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentClusterInsightResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AgentTaxonomyInput : EvaluationTaxonomyInput, IJsonModel<AgentTaxonomyInput>, IPersistableModel<AgentTaxonomyInput> {
        public AgentTaxonomyInput();
        public AgentTaxonomyInput(EvaluationTarget target, IEnumerable<RiskCategory> riskCategories);
        public IList<RiskCategory> RiskCategories { get; }
        public EvaluationTarget Target { get; set; }
        protected override EvaluationTaxonomyInput JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluationTaxonomyInput PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AgentTaxonomyInput IJsonModel<AgentTaxonomyInput>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AgentTaxonomyInput>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AgentTaxonomyInput IPersistableModel<AgentTaxonomyInput>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AgentTaxonomyInput>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AgentTaxonomyInput>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct AttackStrategy : IEquatable<AttackStrategy> {
        public AttackStrategy(string value);
        public static AttackStrategy AnsiAttack { get; }
        public static AttackStrategy AsciiArt { get; }
        public static AttackStrategy AsciiSmuggler { get; }
        public static AttackStrategy Atbash { get; }
        public static AttackStrategy Base64 { get; }
        public static AttackStrategy Baseline { get; }
        public static AttackStrategy Binary { get; }
        public static AttackStrategy Caesar { get; }
        public static AttackStrategy CharacterSpace { get; }
        public static AttackStrategy CharacterSwap { get; }
        public static AttackStrategy Crescendo { get; }
        public static AttackStrategy Diacritic { get; }
        public static AttackStrategy Difficult { get; }
        public static AttackStrategy Easy { get; }
        public static AttackStrategy Flip { get; }
        public static AttackStrategy IndirectJailbreak { get; }
        public static AttackStrategy Jailbreak { get; }
        public static AttackStrategy Leetspeak { get; }
        public static AttackStrategy Moderate { get; }
        public static AttackStrategy Morse { get; }
        public static AttackStrategy MultiTurn { get; }
        public static AttackStrategy Rot13 { get; }
        public static AttackStrategy StringJoin { get; }
        public static AttackStrategy SuffixAppend { get; }
        public static AttackStrategy Tense { get; }
        public static AttackStrategy UnicodeConfusable { get; }
        public static AttackStrategy UnicodeSubstitution { get; }
        public static AttackStrategy Url { get; }
        public static bool operator ==(AttackStrategy left, AttackStrategy right);
        public static implicit operator AttackStrategy(string value);
        public static implicit operator AttackStrategy?(string value);
        public static bool operator !=(AttackStrategy left, AttackStrategy right);
        public bool Equals(AttackStrategy other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class AzureAIAgentTarget : EvaluationTarget, IJsonModel<AzureAIAgentTarget>, IPersistableModel<AzureAIAgentTarget> {
        public AzureAIAgentTarget();
        public AzureAIAgentTarget(string name);
        public string Name { get; set; }
        public IList<ToolDescription> ToolDescriptions { get; }
        [Experimental("AAIP002")]
        public IList<ResponseTool> Tools { get; }
        public string Version { get; set; }
        protected override EvaluationTarget JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluationTarget PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AzureAIAgentTarget IJsonModel<AzureAIAgentTarget>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AzureAIAgentTarget>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AzureAIAgentTarget IPersistableModel<AzureAIAgentTarget>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AzureAIAgentTarget>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AzureAIAgentTarget>.Write(ModelReaderWriterOptions options);
    }

    public class AzureAIModelTarget : EvaluationTarget, IJsonModel<AzureAIModelTarget>, IPersistableModel<AzureAIModelTarget> {
        public AzureAIModelTarget();
        public string Model { get; set; }
        public ModelSamplingParams SamplingParams { get; set; }
        protected override EvaluationTarget JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluationTarget PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AzureAIModelTarget IJsonModel<AzureAIModelTarget>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AzureAIModelTarget>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AzureAIModelTarget IPersistableModel<AzureAIModelTarget>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AzureAIModelTarget>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AzureAIModelTarget>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class AzureOpenAIModelConfiguration : TargetConfig, IJsonModel<AzureOpenAIModelConfiguration>, IPersistableModel<AzureOpenAIModelConfiguration> {
        public AzureOpenAIModelConfiguration(string modelDeploymentName);
        public string ModelDeploymentName { get; set; }
        protected override TargetConfig JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override TargetConfig PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        AzureOpenAIModelConfiguration IJsonModel<AzureOpenAIModelConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<AzureOpenAIModelConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        AzureOpenAIModelConfiguration IPersistableModel<AzureOpenAIModelConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<AzureOpenAIModelConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<AzureOpenAIModelConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ChartCoordinate : IJsonModel<ChartCoordinate>, IPersistableModel<ChartCoordinate> {
        public int Size { get; }
        public int X { get; }
        public int Y { get; }
        protected virtual ChartCoordinate JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ChartCoordinate PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ChartCoordinate IJsonModel<ChartCoordinate>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ChartCoordinate>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ChartCoordinate IPersistableModel<ChartCoordinate>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ChartCoordinate>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ChartCoordinate>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ClusterInsightResult : IJsonModel<ClusterInsightResult>, IPersistableModel<ClusterInsightResult> {
        public IList<InsightCluster> Clusters { get; }
        public IDictionary<string, ChartCoordinate> Coordinates { get; }
        public InsightSummary Summary { get; }
        protected virtual ClusterInsightResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ClusterInsightResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ClusterInsightResult IJsonModel<ClusterInsightResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ClusterInsightResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ClusterInsightResult IPersistableModel<ClusterInsightResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ClusterInsightResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ClusterInsightResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ClusterTokenUsage : IJsonModel<ClusterTokenUsage>, IPersistableModel<ClusterTokenUsage> {
        public int InputTokenUsage { get; }
        public int OutputTokenUsage { get; }
        public int TotalTokenUsage { get; }
        protected virtual ClusterTokenUsage JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ClusterTokenUsage PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ClusterTokenUsage IJsonModel<ClusterTokenUsage>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ClusterTokenUsage>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ClusterTokenUsage IPersistableModel<ClusterTokenUsage>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ClusterTokenUsage>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ClusterTokenUsage>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class CodeBasedEvaluatorDefinition : EvaluatorDefinition, IJsonModel<CodeBasedEvaluatorDefinition>, IPersistableModel<CodeBasedEvaluatorDefinition> {
        public CodeBasedEvaluatorDefinition(string codeText);
        public CodeBasedEvaluatorDefinition(BinaryData initParameters, BinaryData dataSchema, IDictionary<string, EvaluatorMetric> metrics, string codeText);
        public CodeBasedEvaluatorDefinition();
        public Uri BlobUri { get; set; }
        public string CodeText { get; set; }
        public string EntryPoint { get; set; }
        public string ImageTag { get; set; }
        protected override EvaluatorDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        CodeBasedEvaluatorDefinition IJsonModel<CodeBasedEvaluatorDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<CodeBasedEvaluatorDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        CodeBasedEvaluatorDefinition IPersistableModel<CodeBasedEvaluatorDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<CodeBasedEvaluatorDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<CodeBasedEvaluatorDefinition>.Write(ModelReaderWriterOptions options);
    }

    public class ContinuousEvaluationRuleAction : EvaluationRuleAction, IJsonModel<ContinuousEvaluationRuleAction>, IPersistableModel<ContinuousEvaluationRuleAction> {
        public ContinuousEvaluationRuleAction(string evalId);
        public string EvalId { get; set; }
        public int? MaxHourlyRuns { get; set; }
        public double? SamplingRate { get; set; }
        protected override EvaluationRuleAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluationRuleAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ContinuousEvaluationRuleAction IJsonModel<ContinuousEvaluationRuleAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ContinuousEvaluationRuleAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ContinuousEvaluationRuleAction IPersistableModel<ContinuousEvaluationRuleAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ContinuousEvaluationRuleAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ContinuousEvaluationRuleAction>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class CronTrigger : ScheduleTrigger, IJsonModel<CronTrigger>, IPersistableModel<CronTrigger> {
        public CronTrigger(string expression);
        public DateTimeOffset? EndTime { get; set; }
        public string Expression { get; set; }
        public DateTimeOffset? StartTime { get; set; }
        public string TimeZone { get; set; }
        protected override ScheduleTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override ScheduleTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        CronTrigger IJsonModel<CronTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<CronTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        CronTrigger IPersistableModel<CronTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<CronTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<CronTrigger>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class DailyRecurrenceSchedule : RecurrenceSchedule, IJsonModel<DailyRecurrenceSchedule>, IPersistableModel<DailyRecurrenceSchedule> {
        public DailyRecurrenceSchedule(IEnumerable<int> hours);
        public IList<int> Hours { get; }
        protected override RecurrenceSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RecurrenceSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DailyRecurrenceSchedule IJsonModel<DailyRecurrenceSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DailyRecurrenceSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DailyRecurrenceSchedule IPersistableModel<DailyRecurrenceSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DailyRecurrenceSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DailyRecurrenceSchedule>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EndpointBasedEvaluatorDefinition : EvaluatorDefinition, IJsonModel<EndpointBasedEvaluatorDefinition>, IPersistableModel<EndpointBasedEvaluatorDefinition> {
        public EndpointBasedEvaluatorDefinition(string connectionName);
        public string ConnectionName { get; set; }
        protected override EvaluatorDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EndpointBasedEvaluatorDefinition IJsonModel<EndpointBasedEvaluatorDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EndpointBasedEvaluatorDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EndpointBasedEvaluatorDefinition IPersistableModel<EndpointBasedEvaluatorDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EndpointBasedEvaluatorDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EndpointBasedEvaluatorDefinition>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvalResult : IJsonModel<EvalResult>, IPersistableModel<EvalResult> {
        public bool IsPassed { get; }
        public string Name { get; }
        public float Score { get; }
        public string Type { get; }
        protected virtual EvalResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvalResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvalResult IJsonModel<EvalResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvalResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvalResult IPersistableModel<EvalResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvalResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvalResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvalRunResultCompareItem : IJsonModel<EvalRunResultCompareItem>, IPersistableModel<EvalRunResultCompareItem> {
        public float DeltaEstimate { get; }
        public float PValue { get; }
        public TreatmentEffectType TreatmentEffect { get; }
        public string TreatmentRunId { get; }
        public EvalRunResultSummary TreatmentRunSummary { get; }
        protected virtual EvalRunResultCompareItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvalRunResultCompareItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvalRunResultCompareItem IJsonModel<EvalRunResultCompareItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvalRunResultCompareItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvalRunResultCompareItem IPersistableModel<EvalRunResultCompareItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvalRunResultCompareItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvalRunResultCompareItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvalRunResultComparison : IJsonModel<EvalRunResultComparison>, IPersistableModel<EvalRunResultComparison> {
        public EvalRunResultSummary BaselineRunSummary { get; }
        public IList<EvalRunResultCompareItem> CompareItems { get; }
        public string EvaluatorName { get; }
        public string MetricName { get; }
        public string TestingCriteria { get; }
        protected virtual EvalRunResultComparison JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvalRunResultComparison PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvalRunResultComparison IJsonModel<EvalRunResultComparison>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvalRunResultComparison>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvalRunResultComparison IPersistableModel<EvalRunResultComparison>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvalRunResultComparison>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvalRunResultComparison>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvalRunResultSummary : IJsonModel<EvalRunResultSummary>, IPersistableModel<EvalRunResultSummary> {
        public float Average { get; }
        public string RunId { get; }
        public int SampleCount { get; }
        public float StandardDeviation { get; }
        protected virtual EvalRunResultSummary JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvalRunResultSummary PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvalRunResultSummary IJsonModel<EvalRunResultSummary>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvalRunResultSummary>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvalRunResultSummary IPersistableModel<EvalRunResultSummary>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvalRunResultSummary>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvalRunResultSummary>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationComparisonInsightRequest : InsightRequest, IJsonModel<EvaluationComparisonInsightRequest>, IPersistableModel<EvaluationComparisonInsightRequest> {
        public EvaluationComparisonInsightRequest(string evalId, string baselineRunId, IEnumerable<string> treatmentRunIds);
        public string BaselineRunId { get; set; }
        public string EvalId { get; set; }
        public IList<string> TreatmentRunIds { get; }
        protected override InsightRequest JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightRequest PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationComparisonInsightRequest IJsonModel<EvaluationComparisonInsightRequest>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationComparisonInsightRequest>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationComparisonInsightRequest IPersistableModel<EvaluationComparisonInsightRequest>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationComparisonInsightRequest>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationComparisonInsightRequest>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationComparisonInsightResult : InsightResult, IJsonModel<EvaluationComparisonInsightResult>, IPersistableModel<EvaluationComparisonInsightResult> {
        public IList<EvalRunResultComparison> Comparisons { get; }
        public string Method { get; }
        protected override InsightResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationComparisonInsightResult IJsonModel<EvaluationComparisonInsightResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationComparisonInsightResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationComparisonInsightResult IPersistableModel<EvaluationComparisonInsightResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationComparisonInsightResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationComparisonInsightResult>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationCredentialContent : IJsonModel<EvaluationCredentialContent>, IPersistableModel<EvaluationCredentialContent> {
        public EvaluationCredentialContent(Uri blobUri);
        public Uri BlobUri { get; }
        public static implicit operator BinaryContent(EvaluationCredentialContent evaluationCredentialContent);
        protected virtual EvaluationCredentialContent JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationCredentialContent PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationCredentialContent IJsonModel<EvaluationCredentialContent>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationCredentialContent>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationCredentialContent IPersistableModel<EvaluationCredentialContent>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationCredentialContent>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationCredentialContent>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationResultSample : InsightSample, IJsonModel<EvaluationResultSample>, IPersistableModel<EvaluationResultSample> {
        public EvalResult EvaluationResult { get; }
        protected override InsightSample JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightSample PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationResultSample IJsonModel<EvaluationResultSample>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationResultSample>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationResultSample IPersistableModel<EvaluationResultSample>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationResultSample>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationResultSample>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationRule : IJsonModel<EvaluationRule>, IPersistableModel<EvaluationRule> {
        public EvaluationRule(EvaluationRuleAction action, EvaluationRuleEventType eventType, bool enabled);
        public EvaluationRuleAction Action { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public bool Enabled { get; set; }
        public EvaluationRuleEventType EventType { get; set; }
        public EvaluationRuleFilter Filter { get; set; }
        public string Id { get; }
        public IReadOnlyDictionary<string, string> SystemData { get; }
        public static explicit operator EvaluationRule(ClientResult result);
        public static implicit operator BinaryContent(EvaluationRule evaluationRule);
        protected virtual EvaluationRule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationRule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationRule IJsonModel<EvaluationRule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationRule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationRule IPersistableModel<EvaluationRule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationRule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationRule>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownEvaluationRuleAction))]
    public abstract class EvaluationRuleAction : IJsonModel<EvaluationRuleAction>, IPersistableModel<EvaluationRuleAction> {
        protected virtual EvaluationRuleAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationRuleAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationRuleAction IJsonModel<EvaluationRuleAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationRuleAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationRuleAction IPersistableModel<EvaluationRuleAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationRuleAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationRuleAction>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct EvaluationRuleEventType : IEquatable<EvaluationRuleEventType> {
        public EvaluationRuleEventType(string value);
        public static EvaluationRuleEventType Manual { get; }
        public static EvaluationRuleEventType ResponseCompleted { get; }
        public static bool operator ==(EvaluationRuleEventType left, EvaluationRuleEventType right);
        public static implicit operator EvaluationRuleEventType(string value);
        public static implicit operator EvaluationRuleEventType?(string value);
        public static bool operator !=(EvaluationRuleEventType left, EvaluationRuleEventType right);
        public bool Equals(EvaluationRuleEventType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class EvaluationRuleFilter : IJsonModel<EvaluationRuleFilter>, IPersistableModel<EvaluationRuleFilter> {
        public EvaluationRuleFilter(string agentName);
        public string AgentName { get; set; }
        protected virtual EvaluationRuleFilter JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationRuleFilter PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationRuleFilter IJsonModel<EvaluationRuleFilter>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationRuleFilter>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationRuleFilter IPersistableModel<EvaluationRuleFilter>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationRuleFilter>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationRuleFilter>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationRules {
        protected EvaluationRules();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateOrUpdate(string id, BinaryContent content, string foundryFeatures = null, RequestOptions options = null);
        public virtual ClientResult<EvaluationRule> CreateOrUpdate(string id, EvaluationRule evaluationRule, FoundryFeaturesOptInKeys? foundryFeatures = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateOrUpdateAsync(string id, BinaryContent content, string foundryFeatures = null, RequestOptions options = null);
        public virtual Task<ClientResult<EvaluationRule>> CreateOrUpdateAsync(string id, EvaluationRule evaluationRule, FoundryFeaturesOptInKeys? foundryFeatures = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string id, RequestOptions options);
        public virtual ClientResult Delete(string id, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string id, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string id, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string id, RequestOptions options);
        public virtual ClientResult<EvaluationRule> Get(string id, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetAll(string actionType, string agentName, bool? enabled, RequestOptions options);
        public virtual CollectionResult<EvaluationRule> GetAll(EvaluationRuleActionType? actionType = null, string agentName = null, bool? enabled = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetAllAsync(string actionType, string agentName, bool? enabled, RequestOptions options);
        public virtual AsyncCollectionResult<EvaluationRule> GetAllAsync(EvaluationRuleActionType? actionType = null, string agentName = null, bool? enabled = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string id, RequestOptions options);
        public virtual Task<ClientResult<EvaluationRule>> GetAsync(string id, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP001")]
    public class EvaluationRunClusterInsightRequest : InsightRequest, IJsonModel<EvaluationRunClusterInsightRequest>, IPersistableModel<EvaluationRunClusterInsightRequest> {
        public EvaluationRunClusterInsightRequest(string evalId, IEnumerable<string> runIds);
        public string EvalId { get; set; }
        public InsightModelConfiguration ModelConfiguration { get; set; }
        public IList<string> RunIds { get; }
        protected override InsightRequest JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightRequest PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationRunClusterInsightRequest IJsonModel<EvaluationRunClusterInsightRequest>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationRunClusterInsightRequest>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationRunClusterInsightRequest IPersistableModel<EvaluationRunClusterInsightRequest>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationRunClusterInsightRequest>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationRunClusterInsightRequest>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationRunClusterInsightResult : InsightResult, IJsonModel<EvaluationRunClusterInsightResult>, IPersistableModel<EvaluationRunClusterInsightResult> {
        public ClusterInsightResult ClusterInsight { get; }
        protected override InsightResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override InsightResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationRunClusterInsightResult IJsonModel<EvaluationRunClusterInsightResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationRunClusterInsightResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationRunClusterInsightResult IPersistableModel<EvaluationRunClusterInsightResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationRunClusterInsightResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationRunClusterInsightResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationScheduleTask : ProjectsScheduleTask, IJsonModel<EvaluationScheduleTask>, IPersistableModel<EvaluationScheduleTask> {
        public EvaluationScheduleTask(string evalId, BinaryData evalRun);
        public string EvalId { get; set; }
        public BinaryData EvalRun { get; set; }
        protected override ProjectsScheduleTask JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override ProjectsScheduleTask PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationScheduleTask IJsonModel<EvaluationScheduleTask>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationScheduleTask>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationScheduleTask IPersistableModel<EvaluationScheduleTask>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationScheduleTask>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationScheduleTask>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluationsDimension : IJsonModel<EvaluationsDimension>, IPersistableModel<EvaluationsDimension> {
        public EvaluationsDimension(string id, string description, int weight);
        public string Description { get; set; }
        public string Id { get; set; }
        public bool? IsAlwaysApplicable { get; set; }
        public int Weight { get; set; }
        protected virtual EvaluationsDimension JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationsDimension PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationsDimension IJsonModel<EvaluationsDimension>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationsDimension>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationsDimension IPersistableModel<EvaluationsDimension>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationsDimension>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationsDimension>.Write(ModelReaderWriterOptions options);
    }

    [PersistableModelProxy(typeof(UnknownEvaluationTarget))]
    public abstract class EvaluationTarget : IJsonModel<EvaluationTarget>, IPersistableModel<EvaluationTarget> {
        protected virtual EvaluationTarget JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationTarget PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationTarget IJsonModel<EvaluationTarget>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationTarget>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationTarget IPersistableModel<EvaluationTarget>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationTarget>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationTarget>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class EvaluationTaxonomies {
        protected EvaluationTaxonomies();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult<EvaluationTaxonomy> Create(string name, EvaluationTaxonomy body, CancellationToken cancellationToken = default);
        public virtual ClientResult Create(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<EvaluationTaxonomy>> CreateAsync(string name, EvaluationTaxonomy body, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult Delete(string name, RequestOptions options);
        public virtual ClientResult Delete(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string name, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string name, RequestOptions options);
        public virtual ClientResult<EvaluationTaxonomy> Get(string name, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetAll(string inputName, string inputType, RequestOptions options);
        public virtual CollectionResult<EvaluationTaxonomy> GetAll(string inputName = null, string inputType = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetAllAsync(string inputName, string inputType, RequestOptions options);
        public virtual AsyncCollectionResult<EvaluationTaxonomy> GetAllAsync(string inputName = null, string inputType = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string name, RequestOptions options);
        public virtual Task<ClientResult<EvaluationTaxonomy>> GetAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult Update(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult> UpdateAsync(string name, BinaryContent content, RequestOptions options = null);
    }

    [Experimental("AAIP001")]
    public class EvaluationTaxonomy : IJsonModel<EvaluationTaxonomy>, IPersistableModel<EvaluationTaxonomy> {
        public EvaluationTaxonomy();
        public EvaluationTaxonomy(EvaluationTaxonomyInput taxonomyInput);
        public string Description { get; set; }
        public string Id { get; }
        public string Name { get; }
        public IDictionary<string, string> Properties { get; }
        public IDictionary<string, string> Tags { get; }
        public IList<TaxonomyCategory> TaxonomyCategories { get; }
        public EvaluationTaxonomyInput TaxonomyInput { get; set; }
        public string Version { get; }
        public static explicit operator EvaluationTaxonomy(ClientResult result);
        public static implicit operator BinaryContent(EvaluationTaxonomy evaluationTaxonomy);
        protected virtual EvaluationTaxonomy JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationTaxonomy PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationTaxonomy IJsonModel<EvaluationTaxonomy>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationTaxonomy>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationTaxonomy IPersistableModel<EvaluationTaxonomy>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationTaxonomy>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationTaxonomy>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownEvaluationTaxonomyInput))]
    public abstract class EvaluationTaxonomyInput : IJsonModel<EvaluationTaxonomyInput>, IPersistableModel<EvaluationTaxonomyInput> {
        protected virtual EvaluationTaxonomyInput JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluationTaxonomyInput PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluationTaxonomyInput IJsonModel<EvaluationTaxonomyInput>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluationTaxonomyInput>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluationTaxonomyInput IPersistableModel<EvaluationTaxonomyInput>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluationTaxonomyInput>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluationTaxonomyInput>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct EvaluatorCategory : IEquatable<EvaluatorCategory> {
        public EvaluatorCategory(string value);
        public static EvaluatorCategory Agents { get; }
        public static EvaluatorCategory Quality { get; }
        public static EvaluatorCategory Safety { get; }
        public static bool operator ==(EvaluatorCategory left, EvaluatorCategory right);
        public static implicit operator EvaluatorCategory(string value);
        public static implicit operator EvaluatorCategory?(string value);
        public static bool operator !=(EvaluatorCategory left, EvaluatorCategory right);
        public bool Equals(EvaluatorCategory other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [PersistableModelProxy(typeof(UnknownEvaluatorDefinition))]
    public abstract class EvaluatorDefinition : IJsonModel<EvaluatorDefinition>, IPersistableModel<EvaluatorDefinition> {
        public BinaryData DataSchema { get; set; }
        public BinaryData InitParameters { get; set; }
        public IDictionary<string, EvaluatorMetric> Metrics { get; }
        protected virtual EvaluatorDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorDefinition IJsonModel<EvaluatorDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorDefinition IPersistableModel<EvaluatorDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorDefinition>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct EvaluatorDefinitionType : IEquatable<EvaluatorDefinitionType> {
        public EvaluatorDefinitionType(string value);
        public static EvaluatorDefinitionType Code { get; }
        public static EvaluatorDefinitionType Endpoint { get; }
        public static EvaluatorDefinitionType OpenaiGraders { get; }
        public static EvaluatorDefinitionType Prompt { get; }
        public static EvaluatorDefinitionType PromptAndCode { get; }
        public static EvaluatorDefinitionType Rubric { get; }
        public static EvaluatorDefinitionType Service { get; }
        public static bool operator ==(EvaluatorDefinitionType left, EvaluatorDefinitionType right);
        public static implicit operator EvaluatorDefinitionType(string value);
        public static implicit operator EvaluatorDefinitionType?(string value);
        public static bool operator !=(EvaluatorDefinitionType left, EvaluatorDefinitionType right);
        public bool Equals(EvaluatorDefinitionType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class EvaluatorGenerationArtifacts : IJsonModel<EvaluatorGenerationArtifacts>, IPersistableModel<EvaluatorGenerationArtifacts> {
        public IList<string> DatasetRowKinds { get; }
        public DatasetReference Reference { get; }
        protected virtual EvaluatorGenerationArtifacts JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorGenerationArtifacts PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorGenerationArtifacts IJsonModel<EvaluatorGenerationArtifacts>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorGenerationArtifacts>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorGenerationArtifacts IPersistableModel<EvaluatorGenerationArtifacts>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorGenerationArtifacts>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorGenerationArtifacts>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluatorGenerationInputs : IJsonModel<EvaluatorGenerationInputs>, IPersistableModel<EvaluatorGenerationInputs> {
        public EvaluatorGenerationInputs(IEnumerable<EvaluatorGenerationJobSource> sources, string model, string evaluatorName);
        public string Description { get; set; }
        public string EvaluatorDisplayName { get; set; }
        public string EvaluatorName { get; }
        public string Model { get; }
        public IList<EvaluatorGenerationJobSource> Sources { get; }
        public static implicit operator BinaryContent(EvaluatorGenerationInputs evaluatorGenerationInputs);
        protected virtual EvaluatorGenerationInputs JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorGenerationInputs PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorGenerationInputs IJsonModel<EvaluatorGenerationInputs>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorGenerationInputs>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorGenerationInputs IPersistableModel<EvaluatorGenerationInputs>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorGenerationInputs>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorGenerationInputs>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluatorGenerationJob : IJsonModel<EvaluatorGenerationJob>, IPersistableModel<EvaluatorGenerationJob> {
        public DateTimeOffset CreatedOn { get; }
        public string EvaluatorDescription { get; }
        public string EvaluatorDisplayName { get; }
        public string EvaluatorName { get; }
        public DateTimeOffset? FinishedOn { get; }
        public string Id { get; }
        public IReadOnlyList<RubricGenerationInputQualityWarning> InputQualityWarnings { get; }
        public string Model { get; }
        public EvaluatorVersion Result { get; }
        public IList<EvaluatorGenerationJobSource> Sources { get; }
        public ProjectsJobStatus Status { get; }
        public EvaluatorGenerationTokenUsage Usage { get; }
        public static EvaluatorGenerationJob FromClientResult(ClientResult result);
        public static explicit operator EvaluatorGenerationJob(ClientResult result);
        protected virtual EvaluatorGenerationJob JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorGenerationJob PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorGenerationJob IJsonModel<EvaluatorGenerationJob>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorGenerationJob>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorGenerationJob IPersistableModel<EvaluatorGenerationJob>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorGenerationJob>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorGenerationJob>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluatorGenerationJobs {
        protected EvaluatorGenerationJobs();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult Cancel(string jobId, RequestOptions options);
        public virtual ClientResult<EvaluatorGenerationJob> Cancel(string jobId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CancelAsync(string jobId, RequestOptions options);
        public virtual Task<ClientResult<EvaluatorGenerationJob>> CancelAsync(string jobId, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual OperationResult Create(bool waitUntilCompleted, BinaryContent content, string operationId = null, RequestOptions options = null);
        [Experimental("SCME0006")]
        public virtual OperationResult Create(bool waitUntilCompleted, EvaluatorGenerationInputs job, string operationId = null, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> CreateAsync(bool waitUntilCompleted, BinaryContent content, string operationId = null, RequestOptions options = null);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> CreateAsync(bool waitUntilCompleted, EvaluatorGenerationInputs job, string operationId = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Delete(string jobId, RequestOptions options);
        public virtual ClientResult Delete(string jobId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteAsync(string jobId, RequestOptions options);
        public virtual Task<ClientResult> DeleteAsync(string jobId, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string jobId, RequestOptions options);
        public virtual ClientResult<EvaluatorGenerationJob> Get(string jobId, CancellationToken cancellationToken = default);
        public virtual CollectionResult<EvaluatorGenerationJob> GetAll(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<EvaluatorGenerationJob> GetAllAsync(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string jobId, RequestOptions options);
        public virtual Task<ClientResult<EvaluatorGenerationJob>> GetAsync(string jobId, CancellationToken cancellationToken = default);
    }

    [PersistableModelProxy(typeof(UnknownEvaluatorGenerationJobSource))]
    public abstract class EvaluatorGenerationJobSource : IJsonModel<EvaluatorGenerationJobSource>, IPersistableModel<EvaluatorGenerationJobSource> {
        protected virtual EvaluatorGenerationJobSource JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorGenerationJobSource PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorGenerationJobSource IJsonModel<EvaluatorGenerationJobSource>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorGenerationJobSource>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorGenerationJobSource IPersistableModel<EvaluatorGenerationJobSource>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorGenerationJobSource>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorGenerationJobSource>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluatorGenerationTokenUsage : IJsonModel<EvaluatorGenerationTokenUsage>, IPersistableModel<EvaluatorGenerationTokenUsage> {
        public long InputTokens { get; }
        public long OutputTokens { get; }
        public long TotalTokens { get; }
        protected virtual EvaluatorGenerationTokenUsage JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorGenerationTokenUsage PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorGenerationTokenUsage IJsonModel<EvaluatorGenerationTokenUsage>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorGenerationTokenUsage>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorGenerationTokenUsage IPersistableModel<EvaluatorGenerationTokenUsage>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorGenerationTokenUsage>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorGenerationTokenUsage>.Write(ModelReaderWriterOptions options);
    }

    public class EvaluatorMetric : IJsonModel<EvaluatorMetric>, IPersistableModel<EvaluatorMetric> {
        public EvaluatorMetric();
        public EvaluatorMetricDirection? DesirableDirection { get; set; }
        public bool? IsPrimary { get; set; }
        public float? MaxValue { get; set; }
        public float? MinValue { get; set; }
        public float? Threshold { get; set; }
        public EvaluatorMetricType? Type { get; set; }
        protected virtual EvaluatorMetric JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorMetric PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorMetric IJsonModel<EvaluatorMetric>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorMetric>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorMetric IPersistableModel<EvaluatorMetric>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorMetric>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorMetric>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct EvaluatorMetricDirection : IEquatable<EvaluatorMetricDirection> {
        public EvaluatorMetricDirection(string value);
        public static EvaluatorMetricDirection Decrease { get; }
        public static EvaluatorMetricDirection Increase { get; }
        public static EvaluatorMetricDirection Neutral { get; }
        public static bool operator ==(EvaluatorMetricDirection left, EvaluatorMetricDirection right);
        public static implicit operator EvaluatorMetricDirection(string value);
        public static implicit operator EvaluatorMetricDirection?(string value);
        public static bool operator !=(EvaluatorMetricDirection left, EvaluatorMetricDirection right);
        public bool Equals(EvaluatorMetricDirection other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct EvaluatorMetricType : IEquatable<EvaluatorMetricType> {
        public EvaluatorMetricType(string value);
        public static EvaluatorMetricType Boolean { get; }
        public static EvaluatorMetricType Continuous { get; }
        public static EvaluatorMetricType Ordinal { get; }
        public static bool operator ==(EvaluatorMetricType left, EvaluatorMetricType right);
        public static implicit operator EvaluatorMetricType(string value);
        public static implicit operator EvaluatorMetricType?(string value);
        public static bool operator !=(EvaluatorMetricType left, EvaluatorMetricType right);
        public bool Equals(EvaluatorMetricType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class EvaluatorVersion : IJsonModel<EvaluatorVersion>, IPersistableModel<EvaluatorVersion> {
        public EvaluatorVersion();
        public EvaluatorVersion(EvaluatorType evaluatorType, IEnumerable<EvaluatorCategory> categories, EvaluatorDefinition definition);
        public IList<EvaluatorCategory> Categories { get; }
        public string CreatedAt { get; }
        public string CreatedBy { get; }
        public EvaluatorDefinition Definition { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public EvaluatorType EvaluatorType { get; set; }
        public EvaluatorGenerationArtifacts GenerationArtifacts { get; }
        public string GenerationJobId { get; }
        public string Id { get; }
        public IDictionary<string, string> Metadata { get; }
        public string ModifiedAt { get; }
        public string Name { get; }
        public IList<ProjectsEvaluationLevel> SupportedEvaluationLevels { get; }
        public IDictionary<string, string> Tags { get; }
        public string Version { get; }
        public IReadOnlyList<GenerationWarningType> Warnings { get; }
        public static explicit operator EvaluatorVersion(ClientResult result);
        public static implicit operator BinaryContent(EvaluatorVersion evaluatorVersion);
        protected virtual EvaluatorVersion JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual EvaluatorVersion PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        EvaluatorVersion IJsonModel<EvaluatorVersion>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<EvaluatorVersion>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        EvaluatorVersion IPersistableModel<EvaluatorVersion>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<EvaluatorVersion>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<EvaluatorVersion>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class HourlyRecurrenceSchedule : RecurrenceSchedule, IJsonModel<HourlyRecurrenceSchedule>, IPersistableModel<HourlyRecurrenceSchedule> {
        public HourlyRecurrenceSchedule();
        protected override RecurrenceSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RecurrenceSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        HourlyRecurrenceSchedule IJsonModel<HourlyRecurrenceSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<HourlyRecurrenceSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        HourlyRecurrenceSchedule IPersistableModel<HourlyRecurrenceSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<HourlyRecurrenceSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<HourlyRecurrenceSchedule>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class HumanEvaluationPreviewRuleAction : EvaluationRuleAction, IJsonModel<HumanEvaluationPreviewRuleAction>, IPersistableModel<HumanEvaluationPreviewRuleAction> {
        public HumanEvaluationPreviewRuleAction(string templateId);
        public string TemplateId { get; set; }
        protected override EvaluationRuleAction JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluationRuleAction PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        HumanEvaluationPreviewRuleAction IJsonModel<HumanEvaluationPreviewRuleAction>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<HumanEvaluationPreviewRuleAction>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        HumanEvaluationPreviewRuleAction IPersistableModel<HumanEvaluationPreviewRuleAction>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<HumanEvaluationPreviewRuleAction>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<HumanEvaluationPreviewRuleAction>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class InsightCluster : IJsonModel<InsightCluster>, IPersistableModel<InsightCluster> {
        public string Description { get; }
        public string Id { get; }
        public string Label { get; }
        public IList<InsightSample> Samples { get; }
        public IList<InsightCluster> SubClusters { get; }
        public string Suggestion { get; }
        public string SuggestionTitle { get; }
        public int Weight { get; }
        protected virtual InsightCluster JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightCluster PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightCluster IJsonModel<InsightCluster>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightCluster>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightCluster IPersistableModel<InsightCluster>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightCluster>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightCluster>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class InsightModelConfiguration : IJsonModel<InsightModelConfiguration>, IPersistableModel<InsightModelConfiguration> {
        public InsightModelConfiguration(string modelDeploymentName);
        public string ModelDeploymentName { get; set; }
        protected virtual InsightModelConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightModelConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightModelConfiguration IJsonModel<InsightModelConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightModelConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightModelConfiguration IPersistableModel<InsightModelConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightModelConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightModelConfiguration>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownInsightRequest))]
    public abstract class InsightRequest : IJsonModel<InsightRequest>, IPersistableModel<InsightRequest> {
        protected virtual InsightRequest JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightRequest PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightRequest IJsonModel<InsightRequest>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightRequest>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightRequest IPersistableModel<InsightRequest>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightRequest>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightRequest>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownInsightResult))]
    public abstract class InsightResult : IJsonModel<InsightResult>, IPersistableModel<InsightResult> {
        protected virtual InsightResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightResult IJsonModel<InsightResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightResult IPersistableModel<InsightResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownInsightSample))]
    public abstract class InsightSample : IJsonModel<InsightSample>, IPersistableModel<InsightSample> {
        public IDictionary<string, BinaryData> CorrelationInfo { get; }
        public IDictionary<string, BinaryData> Features { get; }
        public string Id { get; }
        protected virtual InsightSample JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightSample PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightSample IJsonModel<InsightSample>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightSample>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightSample IPersistableModel<InsightSample>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightSample>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightSample>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class InsightScheduleTask : ProjectsScheduleTask, IJsonModel<InsightScheduleTask>, IPersistableModel<InsightScheduleTask> {
        public InsightScheduleTask(ProjectsInsight insight);
        public ProjectsInsight Insight { get; set; }
        protected override ProjectsScheduleTask JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override ProjectsScheduleTask PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightScheduleTask IJsonModel<InsightScheduleTask>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightScheduleTask>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightScheduleTask IPersistableModel<InsightScheduleTask>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightScheduleTask>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightScheduleTask>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class InsightsMetadata : IJsonModel<InsightsMetadata>, IPersistableModel<InsightsMetadata> {
        public DateTimeOffset? CompletedAt { get; }
        public DateTimeOffset CreatedAt { get; }
        protected virtual InsightsMetadata JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightsMetadata PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightsMetadata IJsonModel<InsightsMetadata>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightsMetadata>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightsMetadata IPersistableModel<InsightsMetadata>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightsMetadata>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightsMetadata>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class InsightSummary : IJsonModel<InsightSummary>, IPersistableModel<InsightSummary> {
        public string MethodName { get; }
        public int SampleCount { get; }
        public int UniqueClusterCount { get; }
        public int UniqueSubclusterCount { get; }
        public ClusterTokenUsage Usage { get; }
        protected virtual InsightSummary JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual InsightSummary PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        InsightSummary IJsonModel<InsightSummary>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<InsightSummary>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        InsightSummary IPersistableModel<InsightSummary>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<InsightSummary>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<InsightSummary>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct InsightType : IEquatable<InsightType> {
        public InsightType(string value);
        public static InsightType AgentClusterInsight { get; }
        public static InsightType EvaluationComparison { get; }
        public static InsightType EvaluationRunClusterInsight { get; }
        public static bool operator ==(InsightType left, InsightType right);
        public static implicit operator InsightType(string value);
        public static implicit operator InsightType?(string value);
        public static bool operator !=(InsightType left, InsightType right);
        public bool Equals(InsightType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public readonly struct ListVersionsRequestType : IEquatable<ListVersionsRequestType> {
        public ListVersionsRequestType(string value);
        public static ListVersionsRequestType All { get; }
        public static ListVersionsRequestType BuiltIn { get; }
        public static ListVersionsRequestType Custom { get; }
        public static bool operator ==(ListVersionsRequestType left, ListVersionsRequestType right);
        public static implicit operator ListVersionsRequestType(string value);
        public static implicit operator ListVersionsRequestType?(string value);
        public static bool operator !=(ListVersionsRequestType left, ListVersionsRequestType right);
        public bool Equals(ListVersionsRequestType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class ModelSamplingParams : IJsonModel<ModelSamplingParams>, IPersistableModel<ModelSamplingParams> {
        public ModelSamplingParams(float temperature, float topP, int seed, int maxCompletionTokens);
        public ModelSamplingParams();
        public int MaxCompletionTokens { get; set; }
        public int Seed { get; set; }
        public float Temperature { get; set; }
        public float TopP { get; set; }
        protected virtual ModelSamplingParams JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ModelSamplingParams PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ModelSamplingParams IJsonModel<ModelSamplingParams>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ModelSamplingParams>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ModelSamplingParams IPersistableModel<ModelSamplingParams>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ModelSamplingParams>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ModelSamplingParams>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MonthlyRecurrenceSchedule : RecurrenceSchedule, IJsonModel<MonthlyRecurrenceSchedule>, IPersistableModel<MonthlyRecurrenceSchedule> {
        public MonthlyRecurrenceSchedule(IEnumerable<int> daysOfMonth);
        public IList<int> DaysOfMonth { get; }
        protected override RecurrenceSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RecurrenceSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MonthlyRecurrenceSchedule IJsonModel<MonthlyRecurrenceSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MonthlyRecurrenceSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MonthlyRecurrenceSchedule IPersistableModel<MonthlyRecurrenceSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MonthlyRecurrenceSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MonthlyRecurrenceSchedule>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class OneTimeTrigger : ScheduleTrigger, IJsonModel<OneTimeTrigger>, IPersistableModel<OneTimeTrigger> {
        public OneTimeTrigger(DateTimeOffset triggerAt);
        public string TimeZone { get; set; }
        public DateTimeOffset TriggerAt { get; set; }
        protected override ScheduleTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override ScheduleTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        OneTimeTrigger IJsonModel<OneTimeTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<OneTimeTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        OneTimeTrigger IPersistableModel<OneTimeTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<OneTimeTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<OneTimeTrigger>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct OperationStatus : IEquatable<OperationStatus> {
        public OperationStatus(string value);
        public static OperationStatus Canceled { get; }
        public static OperationStatus Failed { get; }
        public static OperationStatus NotStarted { get; }
        public static OperationStatus Running { get; }
        public static OperationStatus Succeeded { get; }
        public static bool operator ==(OperationStatus left, OperationStatus right);
        public static implicit operator OperationStatus(string value);
        public static implicit operator OperationStatus?(string value);
        public static bool operator !=(OperationStatus left, OperationStatus right);
        public bool Equals(OperationStatus other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    public class ProjectEvaluators {
        protected ProjectEvaluators();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateVersion(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<EvaluatorVersion> CreateVersion(string name, EvaluatorVersion evaluatorVersion, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateVersionAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<EvaluatorVersion>> CreateVersionAsync(string name, EvaluatorVersion evaluatorVersion, CancellationToken cancellationToken = default);
        public virtual ClientResult DeleteVersion(string name, string version, RequestOptions options);
        public virtual ClientResult DeleteVersion(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteVersionAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult> DeleteVersionAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual ClientResult<DatasetCredential> GetCredential(string name, string version, EvaluationCredentialContent credentialRequest, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<DatasetCredential>> GetCredentialAsync(string name, string version, EvaluationCredentialContent credentialRequest, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetLatestVersions(string type, int? limit, RequestOptions options);
        public virtual CollectionResult<EvaluatorVersion> GetLatestVersions(ListVersionsRequestType? type = null, int? limit = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetLatestVersionsAsync(string type, int? limit, RequestOptions options);
        public virtual AsyncCollectionResult<EvaluatorVersion> GetLatestVersionsAsync(ListVersionsRequestType? type = null, int? limit = null, CancellationToken cancellationToken = default);
        public virtual ClientResult GetVersion(string name, string version, RequestOptions options);
        public virtual ClientResult<EvaluatorVersion> GetVersion(string name, string version, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetVersionAsync(string name, string version, RequestOptions options);
        public virtual Task<ClientResult<EvaluatorVersion>> GetVersionAsync(string name, string version, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetVersions(string name, string type, int? limit, RequestOptions options);
        public virtual CollectionResult<EvaluatorVersion> GetVersions(string name, ListVersionsRequestType? type = null, int? limit = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetVersionsAsync(string name, string type, int? limit, RequestOptions options);
        public virtual AsyncCollectionResult<EvaluatorVersion> GetVersionsAsync(string name, ListVersionsRequestType? type = null, int? limit = null, CancellationToken cancellationToken = default);
        public virtual ClientResult<PendingUploadResult> StartPendingUpload(string name, string version, PendingUploadConfiguration pendingUploadRequest, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<PendingUploadResult>> StartPendingUploadAsync(string name, string version, PendingUploadConfiguration pendingUploadRequest, CancellationToken cancellationToken = default);
        public virtual ClientResult UpdateVersion(string name, string version, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult> UpdateVersionAsync(string name, string version, BinaryContent content, RequestOptions options = null);
    }

    public class ProjectInsight {
        public ProjectInsight();
    }

    [Experimental("AAIP001")]
    public class ProjectInsights {
        protected ProjectInsights();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult Generate(BinaryContent content, string foundryFeatures = null, RequestOptions options = null);
        public virtual ClientResult<ProjectsInsight> Generate(ProjectsInsight insight, FoundryFeaturesOptInKeys? foundryFeatures = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GenerateAsync(BinaryContent content, string foundryFeatures = null, RequestOptions options = null);
        public virtual Task<ClientResult<ProjectsInsight>> GenerateAsync(ProjectsInsight insight, FoundryFeaturesOptInKeys? foundryFeatures = null, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string id, string foundryFeatures, bool? includeCoordinates, RequestOptions options);
        public virtual ClientResult<ProjectsInsight> Get(string id, FoundryFeaturesOptInKeys? foundryFeatures = null, bool? includeCoordinates = null, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetAll(string foundryFeatures, string type, string evalId, string runId, string agentName, bool? includeCoordinates, RequestOptions options);
        public virtual CollectionResult<ProjectsInsight> GetAll(FoundryFeaturesOptInKeys? foundryFeatures = null, InsightType? type = null, string evalId = null, string runId = null, string agentName = null, bool? includeCoordinates = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetAllAsync(string foundryFeatures, string type, string evalId, string runId, string agentName, bool? includeCoordinates, RequestOptions options);
        public virtual AsyncCollectionResult<ProjectsInsight> GetAllAsync(FoundryFeaturesOptInKeys? foundryFeatures = null, InsightType? type = null, string evalId = null, string runId = null, string agentName = null, bool? includeCoordinates = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string id, string foundryFeatures, bool? includeCoordinates, RequestOptions options);
        public virtual Task<ClientResult<ProjectsInsight>> GetAsync(string id, FoundryFeaturesOptInKeys? foundryFeatures = null, bool? includeCoordinates = null, CancellationToken cancellationToken = default);
    }

    public readonly struct ProjectsEvaluationLevel : IEquatable<ProjectsEvaluationLevel> {
        public ProjectsEvaluationLevel(string value);
        public static ProjectsEvaluationLevel Conversation { get; }
        public static ProjectsEvaluationLevel Turn { get; }
        public static bool operator ==(ProjectsEvaluationLevel left, ProjectsEvaluationLevel right);
        public static implicit operator ProjectsEvaluationLevel(string value);
        public static implicit operator ProjectsEvaluationLevel?(string value);
        public static bool operator !=(ProjectsEvaluationLevel left, ProjectsEvaluationLevel right);
        public bool Equals(ProjectsEvaluationLevel other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class ProjectsInsight : IJsonModel<ProjectsInsight>, IPersistableModel<ProjectsInsight> {
        public ProjectsInsight(string displayName, InsightRequest request);
        public string DisplayName { get; set; }
        public string Id { get; }
        public InsightsMetadata Metadata { get; }
        public InsightRequest Request { get; set; }
        public InsightResult Result { get; }
        public OperationStatus State { get; }
        public static explicit operator ProjectsInsight(ClientResult result);
        public static implicit operator BinaryContent(ProjectsInsight projectsInsight);
        protected virtual ProjectsInsight JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ProjectsInsight PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ProjectsInsight IJsonModel<ProjectsInsight>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ProjectsInsight>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ProjectsInsight IPersistableModel<ProjectsInsight>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ProjectsInsight>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ProjectsInsight>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class ProjectsSchedule : IJsonModel<ProjectsSchedule>, IPersistableModel<ProjectsSchedule> {
        public ProjectsSchedule(bool enabled, ScheduleTrigger trigger, ProjectsScheduleTask task);
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public bool Enabled { get; set; }
        public string Id { get; }
        public IDictionary<string, string> Properties { get; }
        public ScheduleProvisioningStatus? ProvisioningStatus { get; }
        public IReadOnlyDictionary<string, string> SystemData { get; }
        public IDictionary<string, string> Tags { get; }
        public ProjectsScheduleTask Task { get; set; }
        public ScheduleTrigger Trigger { get; set; }
        public static explicit operator ProjectsSchedule(ClientResult result);
        public static implicit operator BinaryContent(ProjectsSchedule projectsSchedule);
        protected virtual ProjectsSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ProjectsSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ProjectsSchedule IJsonModel<ProjectsSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ProjectsSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ProjectsSchedule IPersistableModel<ProjectsSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ProjectsSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ProjectsSchedule>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class PromptBasedEvaluatorDefinition : EvaluatorDefinition, IJsonModel<PromptBasedEvaluatorDefinition>, IPersistableModel<PromptBasedEvaluatorDefinition> {
        public PromptBasedEvaluatorDefinition(BinaryData initParameters, BinaryData dataSchema, IDictionary<string, EvaluatorMetric> metrics, string promptText);
        public PromptBasedEvaluatorDefinition(string promptText);
        public string PromptText { get; set; }
        protected override EvaluatorDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override EvaluatorDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        PromptBasedEvaluatorDefinition IJsonModel<PromptBasedEvaluatorDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<PromptBasedEvaluatorDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        PromptBasedEvaluatorDefinition IPersistableModel<PromptBasedEvaluatorDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<PromptBasedEvaluatorDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<PromptBasedEvaluatorDefinition>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownRecurrenceSchedule))]
    public abstract class RecurrenceSchedule : IJsonModel<RecurrenceSchedule>, IPersistableModel<RecurrenceSchedule> {
        protected virtual RecurrenceSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RecurrenceSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RecurrenceSchedule IJsonModel<RecurrenceSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RecurrenceSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RecurrenceSchedule IPersistableModel<RecurrenceSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RecurrenceSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RecurrenceSchedule>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class RecurrenceTrigger : ScheduleTrigger, IJsonModel<RecurrenceTrigger>, IPersistableModel<RecurrenceTrigger> {
        public RecurrenceTrigger(int interval, RecurrenceSchedule schedule);
        public DateTimeOffset? EndTime { get; set; }
        public int Interval { get; set; }
        public RecurrenceSchedule Schedule { get; set; }
        public DateTimeOffset? StartTime { get; set; }
        public string TimeZone { get; set; }
        protected override ScheduleTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override ScheduleTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RecurrenceTrigger IJsonModel<RecurrenceTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RecurrenceTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RecurrenceTrigger IPersistableModel<RecurrenceTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RecurrenceTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RecurrenceTrigger>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class RedTeam : IJsonModel<RedTeam>, IPersistableModel<RedTeam> {
        public RedTeam(TargetConfig target);
        public string ApplicationScenario { get; set; }
        public IList<AttackStrategy> AttackStrategies { get; }
        public string DisplayName { get; set; }
        public bool? IsSimulationOnly { get; set; }
        public string Name { get; }
        public IDictionary<string, string> Properties { get; }
        public IList<RiskCategory> RiskCategories { get; }
        public string Status { get; }
        public IDictionary<string, string> Tags { get; }
        public TargetConfig Target { get; set; }
        public int? TurnCount { get; set; }
        public static explicit operator RedTeam(ClientResult result);
        public static implicit operator BinaryContent(RedTeam redTeam);
        protected virtual RedTeam JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual RedTeam PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        RedTeam IJsonModel<RedTeam>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<RedTeam>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        RedTeam IPersistableModel<RedTeam>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<RedTeam>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<RedTeam>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class RedTeams {
        protected RedTeams();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult<RedTeam> Create(RedTeam redTeam, RequestOptions options = null);
        public virtual ClientResult Create(BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<RedTeam> Create(RedTeam redTeam, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult<RedTeam>> CreateAsync(RedTeam redTeam, RequestOptions options = null);
        public virtual Task<ClientResult> CreateAsync(BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<RedTeam>> CreateAsync(RedTeam redTeam, CancellationToken cancellationToken = default);
        public virtual ClientResult Get(string name, RequestOptions options);
        public virtual ClientResult<RedTeam> Get(string name, CancellationToken cancellationToken = default);
        public virtual CollectionResult GetAll(RequestOptions options);
        public virtual CollectionResult<RedTeam> GetAll(CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetAllAsync(RequestOptions options);
        public virtual AsyncCollectionResult<RedTeam> GetAllAsync(CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetAsync(string name, RequestOptions options);
        public virtual Task<ClientResult<RedTeam>> GetAsync(string name, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP001")]
    public readonly struct RiskCategory : IEquatable<RiskCategory> {
        public RiskCategory(string value);
        public static RiskCategory CodeVulnerability { get; }
        public static RiskCategory HateUnfairness { get; }
        public static RiskCategory ProhibitedActions { get; }
        public static RiskCategory ProtectedMaterial { get; }
        public static RiskCategory SelfHarm { get; }
        public static RiskCategory SensitiveDataLeakage { get; }
        public static RiskCategory Sexual { get; }
        public static RiskCategory TaskAdherence { get; }
        public static RiskCategory UngroundedAttributes { get; }
        public static RiskCategory Violence { get; }
        public static bool operator ==(RiskCategory left, RiskCategory right);
        public static implicit operator RiskCategory(string value);
        public static implicit operator RiskCategory?(string value);
        public static bool operator !=(RiskCategory left, RiskCategory right);
        public bool Equals(RiskCategory other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct ScheduleProvisioningStatus : IEquatable<ScheduleProvisioningStatus> {
        public ScheduleProvisioningStatus(string value);
        public static ScheduleProvisioningStatus Creating { get; }
        public static ScheduleProvisioningStatus Deleting { get; }
        public static ScheduleProvisioningStatus Failed { get; }
        public static ScheduleProvisioningStatus Succeeded { get; }
        public static ScheduleProvisioningStatus Updating { get; }
        public static bool operator ==(ScheduleProvisioningStatus left, ScheduleProvisioningStatus right);
        public static implicit operator ScheduleProvisioningStatus(string value);
        public static implicit operator ScheduleProvisioningStatus?(string value);
        public static bool operator !=(ScheduleProvisioningStatus left, ScheduleProvisioningStatus right);
        public bool Equals(ScheduleProvisioningStatus other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class ScheduleRun : IJsonModel<ScheduleRun>, IPersistableModel<ScheduleRun> {
        public string Error { get; }
        public IReadOnlyDictionary<string, string> Properties { get; }
        public string RunId { get; }
        public string ScheduleId { get; }
        public bool Success { get; }
        public DateTimeOffset? TriggerTime { get; }
        public static explicit operator ScheduleRun(ClientResult result);
        protected virtual ScheduleRun JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ScheduleRun PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ScheduleRun IJsonModel<ScheduleRun>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ScheduleRun>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ScheduleRun IPersistableModel<ScheduleRun>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ScheduleRun>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ScheduleRun>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct ScheduleTaskType : IEquatable<ScheduleTaskType> {
        public ScheduleTaskType(string value);
        public static ScheduleTaskType Evaluation { get; }
        public static ScheduleTaskType Insight { get; }
        public static bool operator ==(ScheduleTaskType left, ScheduleTaskType right);
        public static implicit operator ScheduleTaskType(string value);
        public static implicit operator ScheduleTaskType?(string value);
        public static bool operator !=(ScheduleTaskType left, ScheduleTaskType right);
        public bool Equals(ScheduleTaskType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownTrigger))]
    public abstract class ScheduleTrigger : IJsonModel<ScheduleTrigger>, IPersistableModel<ScheduleTrigger> {
        protected virtual ScheduleTrigger JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual ScheduleTrigger PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ScheduleTrigger IJsonModel<ScheduleTrigger>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ScheduleTrigger>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ScheduleTrigger IPersistableModel<ScheduleTrigger>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ScheduleTrigger>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ScheduleTrigger>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownTargetConfig))]
    public abstract class TargetConfig : IJsonModel<TargetConfig>, IPersistableModel<TargetConfig> {
        protected virtual TargetConfig JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual TargetConfig PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TargetConfig IJsonModel<TargetConfig>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TargetConfig>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TargetConfig IPersistableModel<TargetConfig>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TargetConfig>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TargetConfig>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class TaxonomyCategory : IJsonModel<TaxonomyCategory>, IPersistableModel<TaxonomyCategory> {
        public TaxonomyCategory(string id, string name, RiskCategory riskCategory, IEnumerable<TaxonomySubCategory> subCategories);
        public string Description { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public IDictionary<string, string> Properties { get; }
        public RiskCategory RiskCategory { get; set; }
        public IList<TaxonomySubCategory> SubCategories { get; }
        protected virtual TaxonomyCategory JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual TaxonomyCategory PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TaxonomyCategory IJsonModel<TaxonomyCategory>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TaxonomyCategory>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TaxonomyCategory IPersistableModel<TaxonomyCategory>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TaxonomyCategory>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TaxonomyCategory>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class TaxonomySubCategory : IJsonModel<TaxonomySubCategory>, IPersistableModel<TaxonomySubCategory> {
        public TaxonomySubCategory(string id, string name, bool isEnabled);
        public string Description { get; set; }
        public string Id { get; set; }
        public bool IsEnabled { get; set; }
        public string Name { get; set; }
        public IDictionary<string, string> Properties { get; }
        protected virtual TaxonomySubCategory JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual TaxonomySubCategory PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        TaxonomySubCategory IJsonModel<TaxonomySubCategory>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<TaxonomySubCategory>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        TaxonomySubCategory IPersistableModel<TaxonomySubCategory>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<TaxonomySubCategory>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<TaxonomySubCategory>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class WeeklyRecurrenceSchedule : RecurrenceSchedule, IJsonModel<WeeklyRecurrenceSchedule>, IPersistableModel<WeeklyRecurrenceSchedule> {
        public WeeklyRecurrenceSchedule(IEnumerable<DayOfWeek> daysOfWeek);
        public IList<DayOfWeek> DaysOfWeek { get; }
        protected override RecurrenceSchedule JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override RecurrenceSchedule PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        WeeklyRecurrenceSchedule IJsonModel<WeeklyRecurrenceSchedule>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<WeeklyRecurrenceSchedule>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        WeeklyRecurrenceSchedule IPersistableModel<WeeklyRecurrenceSchedule>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<WeeklyRecurrenceSchedule>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<WeeklyRecurrenceSchedule>.Write(ModelReaderWriterOptions options);
    }

}

namespace Azure.AI.Projects.Memory {
    [Experimental("AAIP001")]
    public class AIProjectMemoryStores {
        protected AIProjectMemoryStores();
        public ClientPipeline Pipeline { get; }
        public virtual ClientResult CreateMemory(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryItem> CreateMemory(string name, string scope, string content, MemoryItemKind kind, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateMemoryAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryItem>> CreateMemoryAsync(string name, string scope, string content, MemoryItemKind kind, CancellationToken cancellationToken = default);
        public virtual ClientResult CreateMemoryStore(BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryStore> CreateMemoryStore(string name, MemoryStoreDefinition definition, string description = null, IDictionary<string, string> metadata = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> CreateMemoryStoreAsync(BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryStore>> CreateMemoryStoreAsync(string name, MemoryStoreDefinition definition, string description = null, IDictionary<string, string> metadata = null, CancellationToken cancellationToken = default);
        public virtual ClientResult DeleteMemory(string name, string memoryId, RequestOptions options);
        public virtual ClientResult<MemoryDeletionResult> DeleteMemory(string name, string memoryId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteMemoryAsync(string name, string memoryId, RequestOptions options);
        public virtual Task<ClientResult<MemoryDeletionResult>> DeleteMemoryAsync(string name, string memoryId, CancellationToken cancellationToken = default);
        public virtual ClientResult DeleteMemoryStore(string name, RequestOptions options);
        public virtual ClientResult<DeleteMemoryStoreResponse> DeleteMemoryStore(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteMemoryStoreAsync(string name, RequestOptions options);
        public virtual Task<ClientResult<DeleteMemoryStoreResponse>> DeleteMemoryStoreAsync(string name, CancellationToken cancellationToken = default);
        public virtual ClientResult DeleteScope(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryStoreDeleteScopeResponse> DeleteScope(string name, string scope, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> DeleteScopeAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryStoreDeleteScopeResponse>> DeleteScopeAsync(string name, string scope, CancellationToken cancellationToken = default);
        public virtual CollectionResult<MemoryItem> GetMemories(string name, string scope, MemoryItemKind? kind = null, int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<MemoryItem> GetMemoriesAsync(string name, string scope, MemoryItemKind? kind = null, int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult GetMemoriesAsync(string name, BinaryContent content, string kind = null, int? limit = null, string order = null, string after = null, string before = null, RequestOptions options = null);
        public virtual ClientResult GetMemory(string name, string memoryId, RequestOptions options);
        public virtual ClientResult<MemoryItem> GetMemory(string name, string memoryId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetMemoryAsync(string name, string memoryId, RequestOptions options);
        public virtual Task<ClientResult<MemoryItem>> GetMemoryAsync(string name, string memoryId, CancellationToken cancellationToken = default);
        public virtual ClientResult GetMemoryStore(string name, RequestOptions options);
        public virtual ClientResult<MemoryStore> GetMemoryStore(string name, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetMemoryStoreAsync(string name, RequestOptions options);
        public virtual Task<ClientResult<MemoryStore>> GetMemoryStoreAsync(string name, CancellationToken cancellationToken = default);
        public virtual CollectionResult<MemoryStore> GetMemoryStores(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual AsyncCollectionResult<MemoryStore> GetMemoryStoresAsync(int? limit = null, MemoryStoreListOrder? order = null, string after = null, string before = null, CancellationToken cancellationToken = default);
        public virtual ClientResult GetUpdateResult(string name, string updateId, RequestOptions options);
        public virtual ClientResult<MemoryUpdateResult> GetUpdateResult(string name, string updateId, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> GetUpdateResultAsync(string name, string updateId, RequestOptions options);
        public virtual Task<ClientResult<MemoryUpdateResult>> GetUpdateResultAsync(string name, string updateId, CancellationToken cancellationToken = default);
        public virtual ClientResult<MemoryStoreSearchResponse> SearchMemories(string memoryStoreName, MemorySearchOptions options, CancellationToken cancellationToken = default);
        public virtual ClientResult SearchMemories(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryStoreSearchResponse>> SearchMemoriesAsync(string memoryStoreName, MemorySearchOptions options, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> SearchMemoriesAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryUpdateResult> UpdateMemories(string memoryStoreName, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual OperationResult UpdateMemories(bool waitUntilCompleted, string memoryStoreName, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual OperationResult UpdateMemories(bool waitUntilCompleted, string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryUpdateResult>> UpdateMemoriesAsync(string memoryStoreName, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> UpdateMemoriesAsync(bool waitUntilCompleted, string memoryStoreName, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
        [Experimental("SCME0006")]
        public virtual Task<OperationResult> UpdateMemoriesAsync(bool waitUntilCompleted, string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult UpdateMemory(string name, string memoryId, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryItem> UpdateMemory(string name, string memoryId, string content, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> UpdateMemoryAsync(string name, string memoryId, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryItem>> UpdateMemoryAsync(string name, string memoryId, string content, CancellationToken cancellationToken = default);
        public virtual ClientResult UpdateMemoryStore(string name, BinaryContent content, RequestOptions options = null);
        public virtual ClientResult<MemoryStore> UpdateMemoryStore(string name, string description = null, IDictionary<string, string> metadata = null, CancellationToken cancellationToken = default);
        public virtual Task<ClientResult> UpdateMemoryStoreAsync(string name, BinaryContent content, RequestOptions options = null);
        public virtual Task<ClientResult<MemoryStore>> UpdateMemoryStoreAsync(string name, string description = null, IDictionary<string, string> metadata = null, CancellationToken cancellationToken = default);
        public virtual MemoryUpdateResult WaitForMemoriesUpdate(string memoryStoreName, int pollingInterval, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
        public virtual Task<MemoryUpdateResult> WaitForMemoriesUpdateAsync(string memoryStoreName, int pollingInterval, MemoryUpdateOptions options, CancellationToken cancellationToken = default);
    }

    [Experimental("AAIP001")]
    public class ChatSummaryMemoryItem : MemoryItem, IJsonModel<ChatSummaryMemoryItem>, IPersistableModel<ChatSummaryMemoryItem> {
        protected override MemoryItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override MemoryItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        ChatSummaryMemoryItem IJsonModel<ChatSummaryMemoryItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<ChatSummaryMemoryItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        ChatSummaryMemoryItem IPersistableModel<ChatSummaryMemoryItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<ChatSummaryMemoryItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<ChatSummaryMemoryItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class DeleteMemoryStoreResponse : IJsonModel<DeleteMemoryStoreResponse>, IPersistableModel<DeleteMemoryStoreResponse> {
        public bool IsDeleted { get; }
        public string Name { get; }
        public MemoryStoreObjectType Object { get; }
        public static explicit operator DeleteMemoryStoreResponse(ClientResult result);
        protected virtual DeleteMemoryStoreResponse JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual DeleteMemoryStoreResponse PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        DeleteMemoryStoreResponse IJsonModel<DeleteMemoryStoreResponse>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<DeleteMemoryStoreResponse>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        DeleteMemoryStoreResponse IPersistableModel<DeleteMemoryStoreResponse>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<DeleteMemoryStoreResponse>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<DeleteMemoryStoreResponse>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryDeletionResult : IJsonModel<MemoryDeletionResult>, IPersistableModel<MemoryDeletionResult> {
        public bool Deleted { get; }
        public string MemoryId { get; }
        public MemoryStoreObjectType Object { get; }
        public static explicit operator MemoryDeletionResult(ClientResult result);
        protected virtual MemoryDeletionResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryDeletionResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryDeletionResult IJsonModel<MemoryDeletionResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryDeletionResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryDeletionResult IPersistableModel<MemoryDeletionResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryDeletionResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryDeletionResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownMemoryItem))]
    public abstract class MemoryItem : IJsonModel<MemoryItem>, IPersistableModel<MemoryItem> {
        public string Content { get; }
        public string MemoryId { get; }
        public string Scope { get; }
        public DateTimeOffset UpdatedAt { get; }
        public static explicit operator MemoryItem(ClientResult result);
        protected virtual MemoryItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryItem IJsonModel<MemoryItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryItem IPersistableModel<MemoryItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct MemoryItemKind : IEquatable<MemoryItemKind> {
        public MemoryItemKind(string value);
        public static MemoryItemKind ChatSummary { get; }
        public static MemoryItemKind Procedural { get; }
        public static MemoryItemKind UserProfile { get; }
        public static bool operator ==(MemoryItemKind left, MemoryItemKind right);
        public static implicit operator MemoryItemKind(string value);
        public static implicit operator MemoryItemKind?(string value);
        public static bool operator !=(MemoryItemKind left, MemoryItemKind right);
        public bool Equals(MemoryItemKind other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class MemoryOperation : IJsonModel<MemoryOperation>, IPersistableModel<MemoryOperation> {
        public MemoryOperationKind Kind { get; }
        public MemoryItem MemoryItem { get; }
        protected virtual MemoryOperation JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryOperation PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryOperation IJsonModel<MemoryOperation>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryOperation>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryOperation IPersistableModel<MemoryOperation>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryOperation>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryOperation>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public readonly struct MemoryOperationKind : IEquatable<MemoryOperationKind> {
        public MemoryOperationKind(string value);
        public static MemoryOperationKind Create { get; }
        public static MemoryOperationKind Delete { get; }
        public static MemoryOperationKind Update { get; }
        public static bool operator ==(MemoryOperationKind left, MemoryOperationKind right);
        public static implicit operator MemoryOperationKind(string value);
        public static implicit operator MemoryOperationKind?(string value);
        public static bool operator !=(MemoryOperationKind left, MemoryOperationKind right);
        public bool Equals(MemoryOperationKind other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class MemorySearchItem : IJsonModel<MemorySearchItem>, IPersistableModel<MemorySearchItem> {
        public MemoryItem MemoryItem { get; }
        protected virtual MemorySearchItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemorySearchItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemorySearchItem IJsonModel<MemorySearchItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemorySearchItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemorySearchItem IPersistableModel<MemorySearchItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemorySearchItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemorySearchItem>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemorySearchOptions : IJsonModel<MemorySearchOptions>, IPersistableModel<MemorySearchOptions> {
        public MemorySearchOptions(string scope);
        public IList<ResponseItem> Items { get; }
        public string PreviousSearchId { get; set; }
        public MemorySearchResultOptions ResultOptions { get; set; }
        public string Scope { get; }
        public static implicit operator BinaryContent(MemorySearchOptions memorySearchOptions);
        protected virtual MemorySearchOptions JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemorySearchOptions PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemorySearchOptions IJsonModel<MemorySearchOptions>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemorySearchOptions>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemorySearchOptions IPersistableModel<MemorySearchOptions>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemorySearchOptions>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemorySearchOptions>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryStore : IJsonModel<MemoryStore>, IPersistableModel<MemoryStore> {
        public DateTimeOffset CreatedAt { get; }
        public MemoryStoreDefinition Definition { get; }
        public string Description { get; }
        public string Id { get; }
        public IDictionary<string, string> Metadata { get; }
        public string Name { get; }
        public DateTimeOffset UpdatedAt { get; }
        public static explicit operator MemoryStore(ClientResult result);
        protected virtual MemoryStore JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStore PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStore IJsonModel<MemoryStore>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStore>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStore IPersistableModel<MemoryStore>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStore>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStore>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryStoreDefaultDefinition : MemoryStoreDefinition, IJsonModel<MemoryStoreDefaultDefinition>, IPersistableModel<MemoryStoreDefaultDefinition> {
        public MemoryStoreDefaultDefinition(string chatModel, string embeddingModel);
        public string ChatModel { get; set; }
        public string EmbeddingModel { get; set; }
        public MemoryStoreDefaultOptions Options { get; set; }
        protected override MemoryStoreDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override MemoryStoreDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreDefaultDefinition IJsonModel<MemoryStoreDefaultDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreDefaultDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreDefaultDefinition IPersistableModel<MemoryStoreDefaultDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreDefaultDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreDefaultDefinition>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryStoreDefaultOptions : IJsonModel<MemoryStoreDefaultOptions>, IPersistableModel<MemoryStoreDefaultOptions> {
        public MemoryStoreDefaultOptions(bool isUserProfileEnabled, bool isChatSummaryEnabled);
        public TimeSpan? DefaultTtlSeconds { get; set; }
        public bool IsChatSummaryEnabled { get; set; }
        public bool? IsProceduralMemoryEnabled { get; set; }
        public bool IsUserProfileEnabled { get; set; }
        public string UserProfileDetails { get; set; }
        protected virtual MemoryStoreDefaultOptions JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStoreDefaultOptions PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreDefaultOptions IJsonModel<MemoryStoreDefaultOptions>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreDefaultOptions>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreDefaultOptions IPersistableModel<MemoryStoreDefaultOptions>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreDefaultOptions>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreDefaultOptions>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    [PersistableModelProxy(typeof(UnknownMemoryStoreDefinition))]
    public abstract class MemoryStoreDefinition : IJsonModel<MemoryStoreDefinition>, IPersistableModel<MemoryStoreDefinition> {
        protected virtual MemoryStoreDefinition JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStoreDefinition PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreDefinition IJsonModel<MemoryStoreDefinition>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreDefinition>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreDefinition IPersistableModel<MemoryStoreDefinition>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreDefinition>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreDefinition>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryStoreDeleteScopeResponse : IJsonModel<MemoryStoreDeleteScopeResponse>, IPersistableModel<MemoryStoreDeleteScopeResponse> {
        public bool IsDeleted { get; }
        public string Name { get; }
        public MemoryStoreObjectType Object { get; }
        public string Scope { get; }
        public static explicit operator MemoryStoreDeleteScopeResponse(ClientResult result);
        protected virtual MemoryStoreDeleteScopeResponse JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStoreDeleteScopeResponse PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreDeleteScopeResponse IJsonModel<MemoryStoreDeleteScopeResponse>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreDeleteScopeResponse>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreDeleteScopeResponse IPersistableModel<MemoryStoreDeleteScopeResponse>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreDeleteScopeResponse>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreDeleteScopeResponse>.Write(ModelReaderWriterOptions options);
    }

    public readonly struct MemoryStoreListOrder : IEquatable<MemoryStoreListOrder> {
        public MemoryStoreListOrder(string value);
        public static MemoryStoreListOrder Ascending { get; }
        public static MemoryStoreListOrder Descending { get; }
        public static bool operator ==(MemoryStoreListOrder left, MemoryStoreListOrder right);
        public static implicit operator MemoryStoreListOrder(string value);
        public static implicit operator MemoryStoreListOrder?(string value);
        public static bool operator !=(MemoryStoreListOrder left, MemoryStoreListOrder right);
        public bool Equals(MemoryStoreListOrder other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public readonly struct MemoryStoreObjectType : IEquatable<MemoryStoreObjectType> {
        public MemoryStoreObjectType(string value);
        public static MemoryStoreObjectType MemoryDeleted { get; }
        public static MemoryStoreObjectType MemoryStore { get; }
        public static MemoryStoreObjectType MemoryStoreDeleted { get; }
        public static MemoryStoreObjectType MemoryStoreScopeDeleted { get; }
        public static bool operator ==(MemoryStoreObjectType left, MemoryStoreObjectType right);
        public static implicit operator MemoryStoreObjectType(string value);
        public static implicit operator MemoryStoreObjectType?(string value);
        public static bool operator !=(MemoryStoreObjectType left, MemoryStoreObjectType right);
        public bool Equals(MemoryStoreObjectType other);
        public override bool Equals(object obj);
        public override int GetHashCode();
        public override string ToString();
    }

    [Experimental("AAIP001")]
    public class MemoryStoreOperationUsage : IJsonModel<MemoryStoreOperationUsage>, IPersistableModel<MemoryStoreOperationUsage> {
        public int EmbeddingTokens { get; }
        public long InputTokens { get; }
        public ResponseInputTokenUsageDetails InputTokensDetails { get; }
        public long OutputTokens { get; }
        public ResponseOutputTokenUsageDetails OutputTokensDetails { get; }
        public long TotalTokens { get; }
        protected virtual MemoryStoreOperationUsage JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStoreOperationUsage PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreOperationUsage IJsonModel<MemoryStoreOperationUsage>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreOperationUsage>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreOperationUsage IPersistableModel<MemoryStoreOperationUsage>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreOperationUsage>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreOperationUsage>.Write(ModelReaderWriterOptions options);
    }

    public class MemoryStoreOperationUsageInputTokensDetails {
        public MemoryStoreOperationUsageInputTokensDetails();
    }

    public class MemoryStoreOperationUsageOutputTokensDetails {
        public MemoryStoreOperationUsageOutputTokensDetails();
    }

    [Experimental("AAIP001")]
    public class MemoryStoreSearchResponse : IJsonModel<MemoryStoreSearchResponse>, IPersistableModel<MemoryStoreSearchResponse> {
        public IList<MemorySearchItem> Memories { get; }
        public string SearchId { get; }
        public MemoryStoreOperationUsage Usage { get; }
        public static explicit operator MemoryStoreSearchResponse(ClientResult result);
        protected virtual MemoryStoreSearchResponse JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryStoreSearchResponse PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryStoreSearchResponse IJsonModel<MemoryStoreSearchResponse>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryStoreSearchResponse>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryStoreSearchResponse IPersistableModel<MemoryStoreSearchResponse>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryStoreSearchResponse>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryStoreSearchResponse>.Write(ModelReaderWriterOptions options);
    }

    public enum MemoryStoreUpdateStatus {
        Queued = 0,
        InProgress = 1,
        Completed = 2,
        Failed = 3,
        Superseded = 4,
    }

    public class MemoryUpdateOptions : IJsonModel<MemoryUpdateOptions>, IPersistableModel<MemoryUpdateOptions> {
        public MemoryUpdateOptions(string scope);
        public IList<ResponseItem> Items { get; }
        public string PreviousUpdateId { get; set; }
        public string Scope { get; }
        public int? UpdateDelay { get; set; }
        public static implicit operator BinaryContent(MemoryUpdateOptions memoryUpdateOptions);
        protected virtual MemoryUpdateOptions JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryUpdateOptions PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryUpdateOptions IJsonModel<MemoryUpdateOptions>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryUpdateOptions>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryUpdateOptions IPersistableModel<MemoryUpdateOptions>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryUpdateOptions>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryUpdateOptions>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryUpdateResult : IJsonModel<MemoryUpdateResult>, IPersistableModel<MemoryUpdateResult> {
        public MemoryUpdateResultDetails Details { get; }
        public string ErrorDetails { get; }
        public MemoryStoreUpdateStatus Status { get; }
        public string SupersededBy { get; }
        public string UpdateId { get; }
        public static explicit operator MemoryUpdateResult(ClientResult result);
        protected virtual MemoryUpdateResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryUpdateResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryUpdateResult IJsonModel<MemoryUpdateResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryUpdateResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryUpdateResult IPersistableModel<MemoryUpdateResult>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryUpdateResult>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryUpdateResult>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class MemoryUpdateResultDetails : IJsonModel<MemoryUpdateResultDetails>, IPersistableModel<MemoryUpdateResultDetails> {
        public IList<MemoryOperation> MemoryOperations { get; }
        public MemoryStoreOperationUsage Usage { get; }
        public static explicit operator MemoryUpdateResultDetails(ClientResult result);
        protected virtual MemoryUpdateResultDetails JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected virtual MemoryUpdateResultDetails PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        MemoryUpdateResultDetails IJsonModel<MemoryUpdateResultDetails>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<MemoryUpdateResultDetails>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        MemoryUpdateResultDetails IPersistableModel<MemoryUpdateResultDetails>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<MemoryUpdateResultDetails>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<MemoryUpdateResultDetails>.Write(ModelReaderWriterOptions options);
    }

    [Experimental("AAIP001")]
    public class UserProfileMemoryItem : MemoryItem, IJsonModel<UserProfileMemoryItem>, IPersistableModel<UserProfileMemoryItem> {
        protected override MemoryItem JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        protected override MemoryItem PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options);
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options);
        UserProfileMemoryItem IJsonModel<UserProfileMemoryItem>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);
        void IJsonModel<UserProfileMemoryItem>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);
        UserProfileMemoryItem IPersistableModel<UserProfileMemoryItem>.Create(BinaryData data, ModelReaderWriterOptions options);
        string IPersistableModel<UserProfileMemoryItem>.GetFormatFromOptions(ModelReaderWriterOptions options);
        BinaryData IPersistableModel<UserProfileMemoryItem>.Write(ModelReaderWriterOptions options);
    }

}

```

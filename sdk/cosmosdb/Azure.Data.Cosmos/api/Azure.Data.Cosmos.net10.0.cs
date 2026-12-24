namespace Azure.Data.Cosmos
{
    public sealed partial class CosmosAutoscaleSettings
    {
        public CosmosAutoscaleSettings() { }
        [System.Text.Json.Serialization.JsonIgnoreAttribute]
        public uint? IncrementPercent { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("maxThroughput")]
        public ulong MaxThroughput { get { throw null; } set { } }
    }
    public sealed partial class CosmosAvailabilityStrategy
    {
        internal CosmosAvailabilityStrategy() { }
        public static Azure.Data.Cosmos.CosmosAvailabilityStrategy Disabled { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosAvailabilityStrategy Hedging(System.TimeSpan threshold) { throw null; }
    }
    public sealed partial class CosmosBeginReplaceThroughputOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosBeginReplaceThroughputOptions() { }
        public string IfMatchETag { get { throw null; } set { } }
    }
    public sealed partial class CosmosBinaryEncodingOptions
    {
        public CosmosBinaryEncodingOptions() { }
        public bool Disabled { get { throw null; } set { } }
    }
    public sealed partial class CosmosChangeFeedItem<T>
    {
        public CosmosChangeFeedItem() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("current")]
        public T Current { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("metadata")]
        public Azure.Data.Cosmos.CosmosChangeFeedMetadata Metadata { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("previous")]
        public T Previous { get { throw null; } set { } }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public static Azure.Data.Cosmos.CosmosChangeFeedItem<T> Decode(System.BinaryData raw) { throw null; }
        public static Azure.Data.Cosmos.CosmosChangeFeedItem<T> Decode(System.BinaryData raw, System.Text.Json.Serialization.Metadata.JsonTypeInfo<Azure.Data.Cosmos.CosmosChangeFeedItem<T>> typeInfo) { throw null; }
    }
    public sealed partial class CosmosChangeFeedMetadata
    {
        public CosmosChangeFeedMetadata() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("lsn")]
        public long? Lsn { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("operationType")]
        public string OperationType { get { throw null; } set { } }
    }
    public enum CosmosChangeFeedMode
    {
        LatestVersion = 1,
        AllVersionsAndDeletes = 2,
    }
    public sealed partial class CosmosChangeFeedOptions
    {
        public CosmosChangeFeedOptions() { }
        public string ContinuationToken { get { throw null; } set { } }
        public uint MaxFanOut { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosChangeFeedMode Mode { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public int PageSizeHint { get { throw null; } set { } }
        public string SessionToken { get { throw null; } set { } }
    }
    public sealed partial class CosmosChangeFeedPolicy
    {
        public CosmosChangeFeedPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("retentionDuration")]
        public ulong RetentionDuration { get { throw null; } set { } }
    }
    public sealed partial class CosmosChangeFeedStartFrom
    {
        internal CosmosChangeFeedStartFrom() { }
        public static Azure.Data.Cosmos.CosmosChangeFeedStartFrom Beginning { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosChangeFeedStartFrom Now { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosChangeFeedStartFrom FromTime(System.DateTimeOffset time) { throw null; }
    }
    public partial class CosmosClient : System.IDisposable
    {
        protected CosmosClient() { }
        [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
        public CosmosClient(Azure.Data.Cosmos.CosmosClientSettings settings) { }
        public CosmosClient(System.Uri endpoint, Azure.AzureKeyCredential credential, Azure.Data.Cosmos.CosmosClientOptions options = null) { }
        public CosmosClient(System.Uri endpoint, Azure.Core.TokenCredential credential, Azure.Data.Cosmos.CosmosClientOptions options = null) { }
        public System.Uri Endpoint { get { throw null; } }
        public static System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosClient> CreateAsync(System.Uri endpoint, Azure.AzureKeyCredential credential, Azure.Data.Cosmos.CosmosClientOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosClient> CreateAsync(System.Uri endpoint, Azure.Core.TokenCredential credential, Azure.Data.Cosmos.CosmosClientOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosDatabaseResponse> CreateDatabaseAsync(Azure.Data.Cosmos.CosmosDatabaseProperties properties, Azure.Data.Cosmos.CosmosCreateDatabaseOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedPager<Azure.Data.Cosmos.CosmosDatabaseProperties> CreateQueryDatabasesPager(Azure.Data.Cosmos.CosmosQuery query, Azure.Data.Cosmos.CosmosManagementQueryOptions options = null) { throw null; }
        public void Dispose() { }
        public virtual Azure.Data.Cosmos.CosmosContainer GetContainer(string databaseId, string containerId) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainer> GetContainerAsync(string databaseId, string containerId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Data.Cosmos.CosmosDatabase GetDatabase(string id) { throw null; }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public static partial class CosmosClientHostExtensions
    {
        public static System.ClientModel.Primitives.IClientBuilder AddCosmosClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddCosmosClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName, System.Action<Azure.Data.Cosmos.CosmosClientSettings> configureSettings) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCosmosClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCosmosClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName, System.Action<Azure.Data.Cosmos.CosmosClientSettings> configureSettings) { throw null; }
    }
    public sealed partial class CosmosClientOptions
    {
        public CosmosClientOptions() { }
        public System.Action<Azure.Data.Cosmos.CosmosOperationDiagnostic> DiagnosticsHandler { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosDiagnosticsVerbosity DiagnosticsVerbosity { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public bool? ResourceNameValidation { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosRoutingStrategy Routing { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosRuntime Runtime { get { throw null; } set { } }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public sealed partial class CosmosClientSettings : System.ClientModel.Primitives.ClientSettings
    {
        public CosmosClientSettings() { }
        public System.Uri Endpoint { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosClientOptions Options { get { throw null; } set { } }
        protected override void BindCore(Microsoft.Extensions.Configuration.IConfigurationSection section) { }
    }
    public sealed partial class CosmosCompositeIndex : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosCompositeIndex() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("order")]
        public string Order { get { throw null; } set { } }
    }
    public sealed partial class CosmosConflictResolutionPolicy
    {
        public CosmosConflictResolutionPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("conflictResolutionPath")]
        public string ConflictResolutionPath { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("conflictResolutionProcedure")]
        public string ConflictResolutionProcedure { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("mode")]
        public string Mode { get { throw null; } set { } }
    }
    public sealed partial class CosmosContainer
    {
        internal CosmosContainer() { }
        public string Id { get { throw null; } }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputPoller> BeginReplaceThroughputAsync(Azure.Data.Cosmos.CosmosThroughputProperties properties, Azure.Data.Cosmos.CosmosBeginReplaceThroughputOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedPager<System.BinaryData> CreateChangeFeedPager(Azure.Data.Cosmos.CosmosFeedScope scope, Azure.Data.Cosmos.CosmosChangeFeedStartFrom startFrom, Azure.Data.Cosmos.CosmosChangeFeedOptions options = null) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> CreateItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, System.BinaryData item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> CreateItemAsync<T>(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> CreateItemAsync<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedPager<System.BinaryData> CreateQueryItemsPager(Azure.Data.Cosmos.CosmosQuery query, Azure.Data.Cosmos.CosmosFeedScope scope, Azure.Data.Cosmos.CosmosQueryOptions options = null) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosFeedPager<T> CreateQueryItemsPager<T>(Azure.Data.Cosmos.CosmosQuery query, Azure.Data.Cosmos.CosmosFeedScope scope, Azure.Data.Cosmos.CosmosQueryOptions options = null) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedPager<T> CreateQueryItemsPager<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, Azure.Data.Cosmos.CosmosQuery query, Azure.Data.Cosmos.CosmosFeedScope scope, Azure.Data.Cosmos.CosmosQueryOptions options = null) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedReader<System.BinaryData> CreateReadManyItemsPager(Azure.Data.Cosmos.CosmosReadManySelection selection, Azure.Data.Cosmos.CosmosReadManyOptions options = null) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosFeedReader<T> CreateReadManyItemsPager<T>(Azure.Data.Cosmos.CosmosReadManySelection selection, Azure.Data.Cosmos.CosmosReadManyOptions options = null) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedReader<T> CreateReadManyItemsPager<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, Azure.Data.Cosmos.CosmosReadManySelection selection, Azure.Data.Cosmos.CosmosReadManyOptions options = null) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch CreateTransactionalBatch(Azure.Data.Cosmos.CosmosPartitionKey partitionKey) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainerResponse> DeleteAsync(Azure.Data.Cosmos.CosmosDeleteContainerOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> DeleteItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosTransactionalBatchResponse> ExecuteTransactionalBatchAsync(Azure.Data.Cosmos.CosmosTransactionalBatch batch, Azure.Data.Cosmos.CosmosTransactionalBatchOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosFeedRange> GetFeedRangeForPartitionKeyAsync(Azure.Data.Cosmos.CosmosPartitionKey partitionKey, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosFeedPage<Azure.Data.Cosmos.CosmosFeedRange>> GetFeedRangesAsync(bool forceRefresh = false, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> PatchItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosPatchOperation> operations, Azure.Data.Cosmos.CosmosPatchItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainerResponse> ReadAsync(Azure.Data.Cosmos.CosmosReadContainerOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> ReadItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputResponse> ReadThroughputAsync(Azure.Data.Cosmos.CosmosReadThroughputOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainerResponse> ReplaceAsync(Azure.Data.Cosmos.CosmosContainerProperties properties, Azure.Data.Cosmos.CosmosReplaceContainerOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> ReplaceItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, System.BinaryData item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> ReplaceItemAsync<T>(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> ReplaceItemAsync<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> UpsertItemAsync(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, System.BinaryData item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> UpsertItemAsync<T>(string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosItemResponse> UpsertItemAsync<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, string id, Azure.Data.Cosmos.CosmosPartitionKey partitionKey, T item, Azure.Data.Cosmos.CosmosItemOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public sealed partial class CosmosContainerProperties : Azure.Data.Cosmos.CosmosResourceProperties
    {
        public CosmosContainerProperties() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("analyticalStorageTtl")]
        public int? AnalyticalStoreTimeToLiveInSeconds { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("changeFeedPolicy")]
        public Azure.Data.Cosmos.CosmosChangeFeedPolicy ChangeFeedPolicy { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("conflictResolutionPolicy")]
        public Azure.Data.Cosmos.CosmosConflictResolutionPolicy ConflictResolutionPolicy { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("defaultTtl")]
        public int? DefaultTimeToLive { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("fullTextPolicy")]
        public Azure.Data.Cosmos.CosmosFullTextPolicy FullTextPolicy { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("indexingPolicy")]
        public Azure.Data.Cosmos.CosmosIndexingPolicy IndexingPolicy { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("partitionKey")]
        public Azure.Data.Cosmos.CosmosPartitionKeyDefinition PartitionKeyDefinition { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("uniqueKeyPolicy")]
        public Azure.Data.Cosmos.CosmosUniqueKeyPolicy UniqueKeyPolicy { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("vectorEmbeddingPolicy")]
        public Azure.Data.Cosmos.CosmosVectorEmbeddingPolicy VectorEmbeddingPolicy { get { throw null; } set { } }
    }
    public sealed partial class CosmosContainerResponse : Azure.Data.Cosmos.CosmosManagementResponse<Azure.Data.Cosmos.CosmosContainerProperties>
    {
        internal CosmosContainerResponse() { }
    }
    public sealed partial class CosmosCreateContainerOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosCreateContainerOptions() { }
        public Azure.Data.Cosmos.CosmosThroughputProperties Throughput { get { throw null; } set { } }
    }
    public sealed partial class CosmosCreateDatabaseOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosCreateDatabaseOptions() { }
        public Azure.Data.Cosmos.CosmosThroughputProperties Throughput { get { throw null; } set { } }
    }
    public sealed partial class CosmosDatabase
    {
        internal CosmosDatabase() { }
        public string Id { get { throw null; } }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputPoller> BeginReplaceThroughputAsync(Azure.Data.Cosmos.CosmosThroughputProperties properties, Azure.Data.Cosmos.CosmosBeginReplaceThroughputOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainerResponse> CreateContainerAsync(Azure.Data.Cosmos.CosmosContainerProperties properties, Azure.Data.Cosmos.CosmosCreateContainerOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosFeedPager<Azure.Data.Cosmos.CosmosContainerProperties> CreateQueryContainersPager(Azure.Data.Cosmos.CosmosQuery query, Azure.Data.Cosmos.CosmosManagementQueryOptions options = null) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosDatabaseResponse> DeleteAsync(Azure.Data.Cosmos.CosmosDeleteDatabaseOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosContainer GetContainer(string id) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosContainer> GetContainerAsync(string id, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosDatabaseResponse> ReadAsync(Azure.Data.Cosmos.CosmosReadDatabaseOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputResponse> ReadThroughputAsync(Azure.Data.Cosmos.CosmosReadThroughputOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public sealed partial class CosmosDatabaseProperties : Azure.Data.Cosmos.CosmosResourceProperties
    {
        public CosmosDatabaseProperties() { }
    }
    public sealed partial class CosmosDatabaseResponse : Azure.Data.Cosmos.CosmosManagementResponse<Azure.Data.Cosmos.CosmosDatabaseProperties>
    {
        internal CosmosDatabaseResponse() { }
    }
    public sealed partial class CosmosDeleteContainerOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosDeleteContainerOptions() { }
    }
    public sealed partial class CosmosDeleteDatabaseOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosDeleteDatabaseOptions() { }
    }
    public sealed partial class CosmosDiagnosticAttempt
    {
        internal CosmosDiagnosticAttempt() { }
        public string Endpoint { get { throw null; } }
        public System.TimeSpan Latency { get { throw null; } }
        public string Region { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public double ServerDurationMilliseconds { get { throw null; } }
        public int StatusCode { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosDiagnostics
    {
        internal CosmosDiagnostics() { }
        public uint AttemptCount { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosDiagnosticAttempt> Attempts { get { throw null; } }
        public bool Compacted { get { throw null; } }
        public bool Completed { get { throw null; } }
        public System.TimeSpan Elapsed { get { throw null; } }
        public bool Failed { get { throw null; } }
        public System.BinaryData Json { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RegionsContacted { get { throw null; } }
        public int StatusCode { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
        public double TotalRequestCharge { get { throw null; } }
    }
    public enum CosmosDiagnosticsVerbosity
    {
        Default = 0,
        Summary = 1,
        Detailed = 2,
    }
    public partial class CosmosException : Azure.RequestFailedException
    {
        internal CosmosException() : base (default(string)) { }
        public string ActivityId { get { throw null; } }
        public uint AttemptCount { get { throw null; } }
        public System.BinaryData Content { get { throw null; } }
        public System.BinaryData Diagnostics { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public bool FromWire { get { throw null; } }
        public System.Collections.Generic.IReadOnlyDictionary<string, string> Headers { get { throw null; } }
        public System.Guid? PatchTrackingId { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public Azure.Data.Cosmos.CosmosResponse Response { get { throw null; } }
        public System.TimeSpan RetryAfter { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosExcludedPath : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosExcludedPath() { }
    }
    public sealed partial class CosmosFeedMetadata
    {
        internal CosmosFeedMetadata() { }
        public string ActivityId { get { throw null; } }
        public uint AttemptCount { get { throw null; } }
        public System.BinaryData Diagnostics { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public string IndexMetrics { get { throw null; } }
        public string QueryMetrics { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int StatusCode { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosFeedPager<T> : Azure.Data.Cosmos.CosmosFeedReader<T>
    {
        internal CosmosFeedPager() { }
        public System.Threading.Tasks.Task<string> GetContinuationTokenAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public sealed partial class CosmosFeedPage<T>
    {
        internal CosmosFeedPage() { }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<T> Items { get { throw null; } }
        public Azure.Data.Cosmos.CosmosFeedMetadata Metadata { get { throw null; } }
    }
    public sealed partial class CosmosFeedRange
    {
        internal CosmosFeedRange() { }
        public bool IsSubsetOf(Azure.Data.Cosmos.CosmosFeedRange other) { throw null; }
        public bool Overlaps(Azure.Data.Cosmos.CosmosFeedRange other) { throw null; }
        public static Azure.Data.Cosmos.CosmosFeedRange Parse(string serialized) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CosmosFeedReader<T> : System.IDisposable
    {
        internal CosmosFeedReader() { }
        public bool HasMoreResults { get { throw null; } }
        public void Dispose() { }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosFeedPage<T>> ReadNextAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public sealed partial class CosmosFeedScope
    {
        internal CosmosFeedScope() { }
        public static Azure.Data.Cosmos.CosmosFeedScope FullContainer { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosFeedScope ForFeedRange(Azure.Data.Cosmos.CosmosFeedRange range) { throw null; }
        public static Azure.Data.Cosmos.CosmosFeedScope ForPartitionKey(Azure.Data.Cosmos.CosmosPartitionKey partitionKey) { throw null; }
    }
    public sealed partial class CosmosFullTextIndex : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosFullTextIndex() { }
    }
    public sealed partial class CosmosFullTextPath
    {
        public CosmosFullTextPath() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("language")]
        public string Language { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("path")]
        public string Path { get { throw null; } set { } }
    }
    public sealed partial class CosmosFullTextPolicy
    {
        public CosmosFullTextPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("defaultLanguage")]
        public string DefaultLanguage { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("fullTextPaths")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosFullTextPath> FullTextPaths { get { throw null; } set { } }
    }
    public sealed partial class CosmosIncludedPath : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosIncludedPath() { }
    }
    public sealed partial class CosmosIndexingPolicy
    {
        public CosmosIndexingPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("automatic")]
        public bool Automatic { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("compositeIndexes")]
        public System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosCompositeIndex>> CompositeIndexes { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("excludedPaths")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosExcludedPath> ExcludedPaths { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("fullTextIndexes")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosFullTextIndex> FullTextIndexes { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("includedPaths")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosIncludedPath> IncludedPaths { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("indexingMode")]
        public string IndexingMode { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("spatialIndexes")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosSpatialIndex> SpatialIndexes { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("vectorIndexes")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosVectorIndex> VectorIndexes { get { throw null; } set { } }
    }
    public abstract partial class CosmosIndexPath
    {
        internal CosmosIndexPath() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("path")]
        public string Path { get { throw null; } set { } }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CosmosItemIdentity
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CosmosItemIdentity(Azure.Data.Cosmos.CosmosPartitionKey partitionKey, string id) { throw null; }
        public string Id { get { throw null; } }
        public Azure.Data.Cosmos.CosmosPartitionKey PartitionKey { get { throw null; } }
    }
    public partial class CosmosItemOptions
    {
        public CosmosItemOptions() { }
        public string IfMatchETag { get { throw null; } set { } }
        public string IfNoneMatchETag { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public string SessionToken { get { throw null; } set { } }
    }
    public sealed partial class CosmosItemResponse
    {
        internal CosmosItemResponse() { }
        public string ActivityId { get { throw null; } }
        public uint AttemptCount { get { throw null; } }
        public System.BinaryData Content { get { throw null; } }
        public System.BinaryData Diagnostics { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public System.Collections.Generic.IReadOnlyDictionary<string, string> Headers { get { throw null; } }
        public System.Guid? PatchTrackingId { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int Status { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public T ReadContent<T>() { throw null; }
        public T ReadContent<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
    }
    public abstract partial class CosmosManagementOptions
    {
        internal CosmosManagementOptions() { }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
    }
    public sealed partial class CosmosManagementQueryOptions
    {
        public CosmosManagementQueryOptions() { }
        public string ContinuationToken { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public int PageSizeHint { get { throw null; } set { } }
    }
    public abstract partial class CosmosManagementResponse<T> where T : Azure.Data.Cosmos.CosmosResourceProperties
    {
        internal CosmosManagementResponse() { }
        public string ActivityId { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public T Properties { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public Azure.Data.Cosmos.CosmosResponse Response { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int Status { get { throw null; } }
    }
    public sealed partial class CosmosNoThroughputOfferException : Azure.RequestFailedException
    {
        internal CosmosNoThroughputOfferException() : base (default(string)) { }
        public Azure.Data.Cosmos.CosmosThroughputResponse Lookup { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosOperationDiagnostic
    {
        internal CosmosOperationDiagnostic() { }
        public string ContainerId { get { throw null; } }
        public string DatabaseId { get { throw null; } }
        public System.BinaryData Diagnostics { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public System.Exception Error { get { throw null; } }
        public string Operation { get { throw null; } }
    }
    public sealed partial class CosmosOperationOptions
    {
        public CosmosOperationOptions() { }
        public Azure.Data.Cosmos.CosmosAvailabilityStrategy AvailabilityStrategy { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosBinaryEncodingOptions BinaryEncoding { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosReadConsistencyStrategy ConsistencyStrategy { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyDictionary<string, string> CustomHeaders { get { throw null; } set { } }
        public bool? EnableContentResponseOnWrite { get { throw null; } set { } }
        public System.TimeSpan? EndpointUnavailabilityTtl { get { throw null; } set { } }
        public System.TimeSpan? EndToEndTimeout { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<string> ExcludedRegions { get { throw null; } set { } }
        public bool? HedgingEnabled { get { throw null; } set { } }
        public uint? MaxFailoverRetryCount { get { throw null; } set { } }
        public uint? MaxSessionRetryCount { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosPatchStrategy PatchStrategy { get { throw null; } set { } }
        public bool? SessionCapturingDisabled { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosThrottlingRetryOptions ThrottlingRetry { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosThroughputControlOptions ThroughputControl { get { throw null; } set { } }
    }
    public sealed partial class CosmosPartitionKey : System.IEquatable<Azure.Data.Cosmos.CosmosPartitionKey>
    {
        public CosmosPartitionKey() { }
        public CosmosPartitionKey(bool value) { }
        public CosmosPartitionKey(double value) { }
        public CosmosPartitionKey(string value) { }
        public int Count { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosPartitionKey None { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosPartitionKey Null { get { throw null; } }
        public static Azure.Data.Cosmos.CosmosPartitionKey Unset { get { throw null; } }
        public Azure.Data.Cosmos.CosmosPartitionKey Append(bool value) { throw null; }
        public Azure.Data.Cosmos.CosmosPartitionKey Append(double value) { throw null; }
        public Azure.Data.Cosmos.CosmosPartitionKey Append(string value) { throw null; }
        public Azure.Data.Cosmos.CosmosPartitionKey AppendNone() { throw null; }
        public Azure.Data.Cosmos.CosmosPartitionKey AppendNull() { throw null; }
        public bool Equals(Azure.Data.Cosmos.CosmosPartitionKey other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
    }
    public sealed partial class CosmosPartitionKeyDefinition
    {
        public CosmosPartitionKeyDefinition() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("kind")]
        public string Kind { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("paths")]
        public System.Collections.Generic.IReadOnlyList<string> Paths { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("version")]
        public int Version { get { throw null; } set { } }
    }
    public sealed partial class CosmosPatchItemOptions : Azure.Data.Cosmos.CosmosItemOptions
    {
        public CosmosPatchItemOptions() { }
        public int? MaxAttempts { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosPatchStrategy Strategy { get { throw null; } set { } }
        public int? TrackingCapacity { get { throw null; } set { } }
        public System.Guid? TrackingId { get { throw null; } set { } }
        public System.TimeSpan? TrackingRetention { get { throw null; } set { } }
    }
    public sealed partial class CosmosPatchOperation
    {
        internal CosmosPatchOperation() { }
        public static Azure.Data.Cosmos.CosmosPatchOperation Add(string path, System.BinaryData value) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public static Azure.Data.Cosmos.CosmosPatchOperation Add(string path, object value) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Add<T>(string path, T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Increment(string path, double value) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Increment(string path, long value) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Move(string from, string path) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Remove(string path) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Replace(string path, System.BinaryData value) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public static Azure.Data.Cosmos.CosmosPatchOperation Replace(string path, object value) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Replace<T>(string path, T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Set(string path, System.BinaryData value) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public static Azure.Data.Cosmos.CosmosPatchOperation Set(string path, object value) { throw null; }
        public static Azure.Data.Cosmos.CosmosPatchOperation Set<T>(string path, T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
    }
    public enum CosmosPatchStrategy
    {
        Unset = 0,
        Auto = 1,
        ClientSide = 2,
        ServerSide = 3,
    }
    public enum CosmosPriorityLevel
    {
        Unset = 0,
        High = 1,
        Low = 2,
    }
    public sealed partial class CosmosQuery
    {
        public CosmosQuery(string text) { }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosQuery WithParameter<T>(string name, T value) { throw null; }
        public Azure.Data.Cosmos.CosmosQuery WithParameter<T>(string name, T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
    }
    public sealed partial class CosmosQueryOptions
    {
        public CosmosQueryOptions() { }
        public string ContinuationToken { get { throw null; } set { } }
        public uint MaxFanOut { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public int PageSizeHint { get { throw null; } set { } }
        public bool? PopulateIndexMetrics { get { throw null; } set { } }
        public bool? PopulateQueryMetrics { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosQueryPlanMode QueryPlanMode { get { throw null; } set { } }
        public string SessionToken { get { throw null; } set { } }
    }
    public enum CosmosQueryPlanMode
    {
        Default = 0,
        LocalPreferred = 1,
        GatewayOnly = 2,
    }
    public enum CosmosReadConsistencyStrategy
    {
        Unset = 0,
        Default = 1,
        Eventual = 2,
        Session = 3,
        GlobalStrong = 4,
        LatestCommitted = 5,
    }
    public sealed partial class CosmosReadContainerOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosReadContainerOptions() { }
    }
    public sealed partial class CosmosReadDatabaseOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosReadDatabaseOptions() { }
    }
    public sealed partial class CosmosReadManyOptions
    {
        public CosmosReadManyOptions() { }
        public uint MaxFanOut { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public int PageSizeHint { get { throw null; } set { } }
        public string SessionToken { get { throw null; } set { } }
    }
    public sealed partial class CosmosReadManySelection
    {
        internal CosmosReadManySelection() { }
        public static Azure.Data.Cosmos.CosmosReadManySelection ForItems(params Azure.Data.Cosmos.CosmosItemIdentity[] items) { throw null; }
        public static Azure.Data.Cosmos.CosmosReadManySelection ForPartitions(params Azure.Data.Cosmos.CosmosPartitionKey[] partitionKeys) { throw null; }
        public Azure.Data.Cosmos.CosmosReadManySelection WithFilter(string predicate) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosReadManySelection WithParameter<T>(string name, T value) { throw null; }
        public Azure.Data.Cosmos.CosmosReadManySelection WithParameter<T>(string name, T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
    }
    public sealed partial class CosmosReadThroughputOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosReadThroughputOptions() { }
    }
    public static partial class CosmosRegions
    {
        public const string ApacSoutheast2 = "apacsoutheast2";
        public const string AustraliaCentral = "australiacentral";
        public const string AustraliaCentral2 = "australiacentral2";
        public const string AustraliaEast = "australiaeast";
        public const string AustraliaSoutheast = "australiasoutheast";
        public const string AustriaEast = "austriaeast";
        public const string BelgiumCentral = "belgiumcentral";
        public const string BleuFranceCentral = "bleufrancecentral";
        public const string BleuFranceSouth = "bleufrancesouth";
        public const string BrazilSouth = "brazilsouth";
        public const string BrazilSoutheast = "brazilsoutheast";
        public const string CanadaCentral = "canadacentral";
        public const string CanadaEast = "canadaeast";
        public const string CentralIndia = "centralindia";
        public const string CentralUS = "centralus";
        public const string CentralUSEuap = "centraluseuap";
        public const string ChileCentral = "chilecentral";
        public const string ChinaEast = "chinaeast";
        public const string ChinaEast2 = "chinaeast2";
        public const string ChinaEast3 = "chinaeast3";
        public const string ChinaNorth = "chinanorth";
        public const string ChinaNorth10 = "chinanorth10";
        public const string ChinaNorth2 = "chinanorth2";
        public const string ChinaNorth3 = "chinanorth3";
        public const string DelosCloudGermanyCentral = "deloscloudgermanycentral";
        public const string DelosCloudGermanyNorth = "deloscloudgermanynorth";
        public const string DenmarkEast = "denmarkeast";
        public const string EastAsia = "eastasia";
        public const string EastEurope = "easteurope";
        public const string EastUS = "eastus";
        public const string EastUS2 = "eastus2";
        public const string EastUS2Euap = "eastus2euap";
        public const string EastUS3 = "eastus3";
        public const string EastUSSlv = "eastusslv";
        public const string EastUSStg = "eastusstg";
        public const string FranceCentral = "francecentral";
        public const string FranceSouth = "francesouth";
        public const string GermanyCentral = "germanycentral";
        public const string GermanyNorth = "germanynorth";
        public const string GermanyNortheast = "germanynortheast";
        public const string GermanyWestCentral = "germanywestcentral";
        public const string IndiaSouthCentral = "indiasouthcentral";
        public const string IndonesiaCentral = "indonesiacentral";
        public const string IsraelCentral = "israelcentral";
        public const string IsraelNorthwest = "israelnorthwest";
        public const string ItalyNorth = "italynorth";
        public const string JapanEast = "japaneast";
        public const string JapanWest = "japanwest";
        public const string JioIndiaCentral = "jioindiacentral";
        public const string JioIndiaWest = "jioindiawest";
        public const string KoreaCentral = "koreacentral";
        public const string KoreaSouth = "koreasouth";
        public const string KoreaSouth2 = "koreasouth2";
        public const string MalaysiaSouth = "malaysiasouth";
        public const string MalaysiaWest = "malaysiawest";
        public const string MexicoCentral = "mexicocentral";
        public const string NewZealandNorth = "newzealandnorth";
        public const string NorthCentralUS = "northcentralus";
        public const string NortheastUS5 = "northeastus5";
        public const string NorthEurope = "northeurope";
        public const string NorthEurope2 = "northeurope2";
        public const string NorwayEast = "norwayeast";
        public const string NorwayWest = "norwaywest";
        public const string PolandCentral = "polandcentral";
        public const string QatarCentral = "qatarcentral";
        public const string SingaporeCentral = "singaporecentral";
        public const string SingaporeNorth = "singaporenorth";
        public const string SouthAfricaNorth = "southafricanorth";
        public const string SouthAfricaWest = "southafricawest";
        public const string SouthCentralUS = "southcentralus";
        public const string SouthCentralUS2 = "southcentralus2";
        public const string SouthCentralUSStg = "southcentralusstg";
        public const string SoutheastAsia = "southeastasia";
        public const string SoutheastUS = "southeastus";
        public const string SoutheastUS3 = "southeastus3";
        public const string SoutheastUS5 = "southeastus5";
        public const string SouthIndia = "southindia";
        public const string SouthwestUS = "southwestus";
        public const string SpainCentral = "spaincentral";
        public const string SwedenCentral = "swedencentral";
        public const string SwedenSouth = "swedensouth";
        public const string SwitzerlandNorth = "switzerlandnorth";
        public const string SwitzerlandWest = "switzerlandwest";
        public const string TaiwanNorth = "taiwannorth";
        public const string TaiwanNorthwest = "taiwannorthwest";
        public const string UAECentral = "uaecentral";
        public const string UAENorth = "uaenorth";
        public const string UKNorth = "uknorth";
        public const string UKSouth = "uksouth";
        public const string UKSouth2 = "uksouth2";
        public const string UKWest = "ukwest";
        public const string USDodCentral = "usdodcentral";
        public const string USDodEast = "usdodeast";
        public const string USDodSouthCentral = "usdodsouthcentral";
        public const string USDodSouthwest = "usdodsouthwest";
        public const string USDodWestCentral = "usdodwestcentral";
        public const string USGovArizona = "usgovarizona";
        public const string USGovIowa = "usgoviowa";
        public const string USGovTexas = "usgovtexas";
        public const string USGovVirginia = "usgovvirginia";
        public const string USGovWyoming = "usgovwyoming";
        public const string USNatEast = "usnateast";
        public const string USNatWest = "usnatwest";
        public const string USSecEast = "usseceast";
        public const string USSecWest = "ussecwest";
        public const string USSecWestCentral = "ussecwestcentral";
        public const string WestCentralUS = "westcentralus";
        public const string WestEurope = "westeurope";
        public const string WestIndia = "westindia";
        public const string WestUS = "westus";
        public const string WestUS2 = "westus2";
        public const string WestUS3 = "westus3";
    }
    public sealed partial class CosmosReplaceContainerOptions : Azure.Data.Cosmos.CosmosManagementOptions
    {
        public CosmosReplaceContainerOptions() { }
        public string IfMatchETag { get { throw null; } set { } }
    }
    public abstract partial class CosmosResourceProperties
    {
        internal CosmosResourceProperties() { }
        [System.Text.Json.Serialization.JsonIncludeAttribute]
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("_etag")]
        public string ETag { get { throw null; } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("id")]
        public string Id { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonIgnoreAttribute]
        public System.DateTimeOffset? LastModified { get { throw null; } }
        [System.Text.Json.Serialization.JsonIncludeAttribute]
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("_rid")]
        public string ResourceId { get { throw null; } }
        [System.Text.Json.Serialization.JsonIncludeAttribute]
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("_self")]
        public string SelfLink { get { throw null; } }
    }
    public sealed partial class CosmosResponse
    {
        internal CosmosResponse() { }
        public string ActivityId { get { throw null; } }
        public uint AttemptCount { get { throw null; } }
        public System.BinaryData Content { get { throw null; } }
        public string ContinuationToken { get { throw null; } }
        public System.BinaryData Diagnostics { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public System.Collections.Generic.IReadOnlyDictionary<string, string> Headers { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int Status { get { throw null; } }
        public int SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosRoutingStrategy
    {
        internal CosmosRoutingStrategy() { }
        public static Azure.Data.Cosmos.CosmosRoutingStrategy PreferredRegions(params string[] regions) { throw null; }
        public static Azure.Data.Cosmos.CosmosRoutingStrategy ProximityTo(string region) { throw null; }
    }
    public sealed partial class CosmosRuntime : System.IDisposable
    {
        public CosmosRuntime() { }
        public CosmosRuntime(Azure.Data.Cosmos.CosmosRuntimeOptions options) { }
        public void Dispose() { }
    }
    public sealed partial class CosmosRuntimeOptions
    {
        public CosmosRuntimeOptions() { }
        public string ApplicationId { get { throw null; } set { } }
        public System.TimeSpan? CpuRefreshInterval { get { throw null; } set { } }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
    }
    public sealed partial class CosmosSpatialIndex : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosSpatialIndex() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("types")]
        public System.Collections.Generic.IReadOnlyList<string> Types { get { throw null; } set { } }
    }
    public sealed partial class CosmosThrottlingRetryOptions
    {
        public CosmosThrottlingRetryOptions() { }
        public uint? MaxRetryCount { get { throw null; } set { } }
        public System.TimeSpan? MaxRetryWaitTime { get { throw null; } set { } }
    }
    public sealed partial class CosmosThroughputControlOptions
    {
        public CosmosThroughputControlOptions() { }
        public Azure.Data.Cosmos.CosmosPriorityLevel PriorityLevel { get { throw null; } set { } }
        public uint? ThroughputBucket { get { throw null; } set { } }
    }
    public sealed partial class CosmosThroughputPoller
    {
        internal CosmosThroughputPoller() { }
        public bool HasCompleted { get { throw null; } }
        public Azure.Data.Cosmos.CosmosThroughputResponse Result { get { throw null; } }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputResponse> PollAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosThroughputResponse> PollUntilDoneAsync(System.TimeSpan? frequency = default(System.TimeSpan?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public sealed partial class CosmosThroughputProperties
    {
        public CosmosThroughputProperties() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("offerAutopilotSettings")]
        public Azure.Data.Cosmos.CosmosAutoscaleSettings Autoscale { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("offerThroughput")]
        public ulong? ManualThroughput { get { throw null; } set { } }
    }
    public sealed partial class CosmosThroughputResponse
    {
        internal CosmosThroughputResponse() { }
        public string ActivityId { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public Azure.Data.Cosmos.CosmosFeedMetadata Metadata { get { throw null; } }
        public Azure.Data.Cosmos.CosmosThroughputProperties Properties { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public int Status { get { throw null; } }
    }
    public sealed partial class CosmosTransactionalBatch
    {
        internal CosmosTransactionalBatch() { }
        public Azure.Data.Cosmos.CosmosPartitionKey PartitionKey { get { throw null; } }
        public Azure.Data.Cosmos.CosmosTransactionalBatch CreateItem(System.BinaryData item) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosTransactionalBatch CreateItem<T>(T item) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch CreateItem<T>(T item, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch DeleteItem(string id, string ifMatchETag = null) { throw null; }
        public System.Threading.Tasks.Task<Azure.Data.Cosmos.CosmosTransactionalBatchResponse> ExecuteAsync(Azure.Data.Cosmos.CosmosTransactionalBatchOptions options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch ReadItem(string id, string ifMatchETag = null, string ifNoneMatchETag = null) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch ReplaceItem(string id, System.BinaryData item, string ifMatchETag = null) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosTransactionalBatch ReplaceItem<T>(string id, T item, string ifMatchETag = null) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch ReplaceItem<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, string id, T item, string ifMatchETag = null) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch UpsertItem(System.BinaryData item, string ifMatchETag = null, string ifNoneMatchETag = null) { throw null; }
        public Azure.Data.Cosmos.CosmosTransactionalBatch UpsertItem<T>(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, T item, string ifMatchETag = null, string ifNoneMatchETag = null) { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.")]
        public Azure.Data.Cosmos.CosmosTransactionalBatch UpsertItem<T>(T item, string ifMatchETag = null, string ifNoneMatchETag = null) { throw null; }
    }
    public sealed partial class CosmosTransactionalBatchOptions
    {
        public CosmosTransactionalBatchOptions() { }
        public Azure.Data.Cosmos.CosmosOperationOptions Operation { get { throw null; } set { } }
        public string SessionToken { get { throw null; } set { } }
    }
    public sealed partial class CosmosTransactionalBatchResponse
    {
        internal CosmosTransactionalBatchResponse() { }
        public string ActivityId { get { throw null; } }
        public System.BinaryData Content { get { throw null; } }
        public Azure.Data.Cosmos.CosmosDiagnostics DiagnosticsSnapshot { get { throw null; } }
        public string ETag { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosTransactionalBatchResult> OperationResults { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public Azure.Data.Cosmos.CosmosResponse Response { get { throw null; } }
        public System.TimeSpan RetryAfter { get { throw null; } }
        public string SessionToken { get { throw null; } }
        public Azure.Data.Cosmos.CosmosResponse SetupResponse { get { throw null; } }
        public int Status { get { throw null; } }
    }
    public sealed partial class CosmosTransactionalBatchResult
    {
        internal CosmosTransactionalBatchResult() { }
        public string ETag { get { throw null; } }
        public double RequestCharge { get { throw null; } }
        public System.BinaryData ResourceBody { get { throw null; } }
        public System.TimeSpan RetryAfter { get { throw null; } }
        public int Status { get { throw null; } }
        public long SubStatusCode { get { throw null; } }
    }
    public sealed partial class CosmosUniqueKey
    {
        public CosmosUniqueKey() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("paths")]
        public System.Collections.Generic.IReadOnlyList<string> Paths { get { throw null; } set { } }
    }
    public sealed partial class CosmosUniqueKeyPolicy
    {
        public CosmosUniqueKeyPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("uniqueKeys")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosUniqueKey> UniqueKeys { get { throw null; } set { } }
    }
    public sealed partial class CosmosVectorEmbedding
    {
        public CosmosVectorEmbedding() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("dataType")]
        public string DataType { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("dimensions")]
        public uint Dimensions { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("distanceFunction")]
        public string DistanceFunction { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("path")]
        public string Path { get { throw null; } set { } }
    }
    public sealed partial class CosmosVectorEmbeddingPolicy
    {
        public CosmosVectorEmbeddingPolicy() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("vectorEmbeddings")]
        public System.Collections.Generic.IReadOnlyList<Azure.Data.Cosmos.CosmosVectorEmbedding> VectorEmbeddings { get { throw null; } set { } }
    }
    public sealed partial class CosmosVectorIndex : Azure.Data.Cosmos.CosmosIndexPath
    {
        public CosmosVectorIndex() { }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("indexingSearchListSize")]
        public uint? IndexingSearchListSize { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("quantizationByteSize")]
        public uint? QuantizationByteSize { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("quantizerType")]
        public string QuantizerType { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("type")]
        public string Type { get { throw null; } set { } }
        [System.Text.Json.Serialization.JsonPropertyNameAttribute("vectorIndexShardKey")]
        public System.Collections.Generic.IReadOnlyList<string> VectorIndexShardKey { get { throw null; } set { } }
    }
}

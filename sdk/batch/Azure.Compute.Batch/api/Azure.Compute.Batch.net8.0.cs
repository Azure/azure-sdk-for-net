namespace Azure.Compute.Batch
{
    public partial class AddTaskCollectionTerminatedException : Azure.Compute.Batch.BatchException
    {
        internal AddTaskCollectionTerminatedException() : base (default(Azure.Compute.Batch.RequestInformation), default(string), default(System.Exception)) { }
        public Azure.Compute.Batch.CreateTaskResult AddTaskResult { get { throw null; } }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AllocationState : System.IEquatable<Azure.Compute.Batch.AllocationState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AllocationState(string value) { throw null; }
        public static Azure.Compute.Batch.AllocationState Resizing { get { throw null; } }
        public static Azure.Compute.Batch.AllocationState Steady { get { throw null; } }
        public static Azure.Compute.Batch.AllocationState Stopping { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.AllocationState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.AllocationState left, Azure.Compute.Batch.AllocationState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.AllocationState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.AllocationState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.AllocationState left, Azure.Compute.Batch.AllocationState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AutomaticOsUpgradePolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>
    {
        public AutomaticOsUpgradePolicy() { }
        public bool? DisableAutomaticRollback { get { throw null; } set { } }
        public bool? EnableAutomaticOsUpgrade { get { throw null; } set { } }
        public bool? OsRollingUpgradeDeferral { get { throw null; } set { } }
        public bool? UseRollingUpgradePolicy { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.AutomaticOsUpgradePolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.AutomaticOsUpgradePolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AutomaticOsUpgradePolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AutomaticOsUpgradePolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutomaticOsUpgradePolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AutoScaleRun : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRun>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRun>
    {
        internal AutoScaleRun() { }
        public Azure.Compute.Batch.AutoScaleRunError Error { get { throw null; } }
        public string Results { get { throw null; } }
        public System.DateTimeOffset Timestamp { get { throw null; } }
        protected virtual Azure.Compute.Batch.AutoScaleRun JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.AutoScaleRun (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.AutoScaleRun PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AutoScaleRun System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRun>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRun>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AutoScaleRun System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRun>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRun>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRun>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AutoScaleRunError : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRunError>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRunError>
    {
        internal AutoScaleRunError() { }
        public string Code { get { throw null; } }
        public string Message { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchNameValuePair> Values { get { throw null; } }
        protected virtual Azure.Compute.Batch.AutoScaleRunError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.AutoScaleRunError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AutoScaleRunError System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRunError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoScaleRunError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AutoScaleRunError System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRunError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRunError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoScaleRunError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AutoUserScope : System.IEquatable<Azure.Compute.Batch.AutoUserScope>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AutoUserScope(string value) { throw null; }
        public static Azure.Compute.Batch.AutoUserScope Pool { get { throw null; } }
        public static Azure.Compute.Batch.AutoUserScope Task { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.AutoUserScope other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.AutoUserScope left, Azure.Compute.Batch.AutoUserScope right) { throw null; }
        public static implicit operator Azure.Compute.Batch.AutoUserScope (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.AutoUserScope? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.AutoUserScope left, Azure.Compute.Batch.AutoUserScope right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AutoUserSpecification : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoUserSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoUserSpecification>
    {
        public AutoUserSpecification() { }
        public Azure.Compute.Batch.ElevationLevel? ElevationLevel { get { throw null; } set { } }
        public Azure.Compute.Batch.AutoUserScope? Scope { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.AutoUserSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.AutoUserSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AutoUserSpecification System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoUserSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AutoUserSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AutoUserSpecification System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoUserSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoUserSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AutoUserSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureBlobFileSystemConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>
    {
        public AzureBlobFileSystemConfiguration(string accountName, string containerName, string relativeMountPath) { }
        public string AccountKey { get { throw null; } set { } }
        public string AccountName { get { throw null; } set { } }
        public string BlobfuseOptions { get { throw null; } set { } }
        public string ContainerName { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodeIdentityReference IdentityReference { get { throw null; } set { } }
        public string RelativeMountPath { get { throw null; } set { } }
        public string SasKey { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.AzureBlobFileSystemConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.AzureBlobFileSystemConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AzureBlobFileSystemConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AzureBlobFileSystemConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureBlobFileSystemConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureComputeBatchContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureComputeBatchContext() { }
        public static Azure.Compute.Batch.AzureComputeBatchContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class AzureFileShareConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureFileShareConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureFileShareConfiguration>
    {
        public AzureFileShareConfiguration(string accountName, string accountKey, System.Uri azureFileUri, string relativeMountPath) { }
        public string AccountKey { get { throw null; } set { } }
        public string AccountName { get { throw null; } set { } }
        public System.Uri AzureFileUri { get { throw null; } set { } }
        public string MountOptions { get { throw null; } set { } }
        public string RelativeMountPath { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.AzureFileShareConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.AzureFileShareConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.AzureFileShareConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureFileShareConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.AzureFileShareConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.AzureFileShareConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureFileShareConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureFileShareConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.AzureFileShareConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchAffinityInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAffinityInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAffinityInfo>
    {
        public BatchAffinityInfo(string affinityId) { }
        public string AffinityId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchAffinityInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchAffinityInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchAffinityInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAffinityInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAffinityInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchAffinityInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAffinityInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAffinityInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAffinityInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchAllTasksCompleteMode : System.IEquatable<Azure.Compute.Batch.BatchAllTasksCompleteMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchAllTasksCompleteMode(string value) { throw null; }
        public static Azure.Compute.Batch.BatchAllTasksCompleteMode NoAction { get { throw null; } }
        public static Azure.Compute.Batch.BatchAllTasksCompleteMode TerminateJob { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchAllTasksCompleteMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchAllTasksCompleteMode left, Azure.Compute.Batch.BatchAllTasksCompleteMode right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchAllTasksCompleteMode (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchAllTasksCompleteMode? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchAllTasksCompleteMode left, Azure.Compute.Batch.BatchAllTasksCompleteMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchApplication : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplication>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplication>
    {
        internal BatchApplication() { }
        public string DisplayName { get { throw null; } }
        public string Id { get { throw null; } }
        public System.Collections.Generic.IList<string> Versions { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchApplication JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchApplication (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchApplication PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchApplication System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplication>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplication>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchApplication System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplication>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplication>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplication>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchApplicationPackageReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplicationPackageReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplicationPackageReference>
    {
        public BatchApplicationPackageReference(string applicationId) { }
        public string ApplicationId { get { throw null; } set { } }
        public string Version { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchApplicationPackageReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchApplicationPackageReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchApplicationPackageReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplicationPackageReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchApplicationPackageReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchApplicationPackageReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplicationPackageReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplicationPackageReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchApplicationPackageReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchAudience : System.IEquatable<Azure.Compute.Batch.BatchAudience>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchAudience(string value) { throw null; }
        public static Azure.Compute.Batch.BatchAudience AzureChina { get { throw null; } }
        public static Azure.Compute.Batch.BatchAudience AzureGovernment { get { throw null; } }
        public static Azure.Compute.Batch.BatchAudience AzurePublicCloud { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchAudience other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchAudience left, Azure.Compute.Batch.BatchAudience right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchAudience (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchAudience left, Azure.Compute.Batch.BatchAudience right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchAutoPoolSpecification : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAutoPoolSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAutoPoolSpecification>
    {
        public BatchAutoPoolSpecification() { }
        public BatchAutoPoolSpecification(Azure.Compute.Batch.BatchPoolLifetimeOption poolLifetimeOption) { }
        public string AutoPoolIdPrefix { get { throw null; } set { } }
        public bool? KeepAlive { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolSpecification Pool { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolLifetimeOption PoolLifetimeOption { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchAutoPoolSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchAutoPoolSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchAutoPoolSpecification System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAutoPoolSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchAutoPoolSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchAutoPoolSpecification System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAutoPoolSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAutoPoolSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchAutoPoolSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchClient
    {
        protected BatchClient() { }
        [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
        public BatchClient(Azure.Compute.Batch.BatchClientSettings settings) { }
        public BatchClient(System.Uri endpoint, Azure.AzureNamedKeyCredential credential) { }
        public BatchClient(System.Uri endpoint, Azure.AzureNamedKeyCredential credential, Azure.Compute.Batch.BatchClientOptions options) { }
        public BatchClient(System.Uri endpoint, Azure.Core.TokenCredential credential) { }
        public BatchClient(System.Uri endpoint, Azure.Core.TokenCredential credential, Azure.Compute.Batch.BatchClientOptions options) { }
        public virtual Azure.Core.Pipeline.HttpPipeline Pipeline { get { throw null; } }
        public virtual Azure.Response CreateJob(Azure.Compute.Batch.BatchJobCreateOptions job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreateJob(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateJobAsync(Azure.Compute.Batch.BatchJobCreateOptions job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateJobAsync(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response CreateJobSchedule(Azure.Compute.Batch.BatchJobScheduleCreateOptions jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreateJobSchedule(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateJobScheduleAsync(Azure.Compute.Batch.BatchJobScheduleCreateOptions jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateJobScheduleAsync(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response CreateNodeUser(string poolId, string nodeId, Azure.Compute.Batch.BatchNodeUserCreateOptions user, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreateNodeUser(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateNodeUserAsync(string poolId, string nodeId, Azure.Compute.Batch.BatchNodeUserCreateOptions user, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateNodeUserAsync(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response CreatePool(Azure.Compute.Batch.BatchPoolCreateOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreatePool(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreatePoolAsync(Azure.Compute.Batch.BatchPoolCreateOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreatePoolAsync(Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response CreateTask(string jobId, Azure.Compute.Batch.BatchTaskCreateOptions task, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreateTask(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateTaskAsync(string jobId, Azure.Compute.Batch.BatchTaskCreateOptions task, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateTaskAsync(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchCreateTaskCollectionResult> CreateTaskCollection(string jobId, Azure.Compute.Batch.BatchTaskGroup taskCollection, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response CreateTaskCollection(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchCreateTaskCollectionResult>> CreateTaskCollectionAsync(string jobId, Azure.Compute.Batch.BatchTaskGroup taskCollection, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateTaskCollectionAsync(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Compute.Batch.CreateTasksResult CreateTasks(string jobId, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskCreateOptions> tasksToAdd, Azure.Compute.Batch.CreateTasksOptions createTasksOptions = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.CreateTasksResult> CreateTasksAsync(string jobId, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskCreateOptions> tasksToAdd, Azure.Compute.Batch.CreateTasksOptions createTasksOptions = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.DeallocateNodeOperation DeallocateNode(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeDeallocateOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.DeallocateNodeOperation> DeallocateNodeAsync(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeDeallocateOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.DeleteJobOperation DeleteJob(Azure.WaitUntil waitUntil, string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.DeleteJobOperation> DeleteJobAsync(Azure.WaitUntil waitUntil, string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.DeleteJobScheduleOperation DeleteJobSchedule(Azure.WaitUntil waitUntil, string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.DeleteJobScheduleOperation> DeleteJobScheduleAsync(Azure.WaitUntil waitUntil, string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DeleteNodeFile(string poolId, string nodeId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DeleteNodeFile(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteNodeFileAsync(string poolId, string nodeId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteNodeFileAsync(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DeleteNodeUser(string poolId, string nodeId, string userName, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DeleteNodeUser(string poolId, string nodeId, string userName, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteNodeUserAsync(string poolId, string nodeId, string userName, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteNodeUserAsync(string poolId, string nodeId, string userName, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.DeletePoolOperation DeletePool(Azure.WaitUntil waitUntil, string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.DeletePoolOperation> DeletePoolAsync(Azure.WaitUntil waitUntil, string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DeleteTask(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DeleteTask(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteTaskAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteTaskAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DeleteTaskFile(string jobId, string taskId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DeleteTaskFile(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteTaskFileAsync(string jobId, string taskId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DeleteTaskFileAsync(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.DisableJobOperation DisableJob(Azure.WaitUntil waitUntil, string jobId, Azure.Compute.Batch.BatchJobDisableOptions disableOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.DisableJobOperation> DisableJobAsync(Azure.WaitUntil waitUntil, string jobId, Azure.Compute.Batch.BatchJobDisableOptions disableOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DisableJobSchedule(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DisableJobSchedule(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisableJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisableJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DisableNodeScheduling(string poolId, string nodeId, Azure.Compute.Batch.BatchNodeDisableSchedulingOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response DisableNodeScheduling(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisableNodeSchedulingAsync(string poolId, string nodeId, Azure.Compute.Batch.BatchNodeDisableSchedulingOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisableNodeSchedulingAsync(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response DisablePoolAutoScale(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response DisablePoolAutoScale(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisablePoolAutoScaleAsync(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> DisablePoolAutoScaleAsync(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.EnableJobOperation EnableJob(Azure.WaitUntil waitUntil, string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.EnableJobOperation> EnableJobAsync(Azure.WaitUntil waitUntil, string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response EnableJobSchedule(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response EnableJobSchedule(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnableJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnableJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response EnableNodeScheduling(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response EnableNodeScheduling(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnableNodeSchedulingAsync(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnableNodeSchedulingAsync(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response EnablePoolAutoScale(string poolId, Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions enableAutoScaleOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response EnablePoolAutoScale(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnablePoolAutoScaleAsync(string poolId, Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions enableAutoScaleOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EnablePoolAutoScaleAsync(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.AutoScaleRun> EvaluatePoolAutoScale(string poolId, Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions evaluateAutoScaleOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response EvaluatePoolAutoScale(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.AutoScaleRun>> EvaluatePoolAutoScaleAsync(string poolId, Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions evaluateAutoScaleOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> EvaluatePoolAutoScaleAsync(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response GetApplication(string applicationId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchApplication> GetApplication(string applicationId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetApplicationAsync(string applicationId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchApplication>> GetApplicationAsync(string applicationId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetApplications(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchApplication> GetApplications(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetApplicationsAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchApplication> GetApplicationsAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetJob(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchJob> GetJob(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetJobAsync(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchJob>> GetJobAsync(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetJobPreparationAndReleaseTaskStatuses(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus> GetJobPreparationAndReleaseTaskStatuses(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetJobPreparationAndReleaseTaskStatusesAsync(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus> GetJobPreparationAndReleaseTaskStatusesAsync(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetJobs(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchJob> GetJobs(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetJobsAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchJob> GetJobsAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetJobSchedule(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchJobSchedule> GetJobSchedule(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchJobSchedule>> GetJobScheduleAsync(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetJobSchedules(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchJobSchedule> GetJobSchedules(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetJobSchedulesAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchJobSchedule> GetJobSchedulesAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetJobsFromSchedule(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchJob> GetJobsFromSchedule(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetJobsFromScheduleAsync(string jobScheduleId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchJob> GetJobsFromScheduleAsync(string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetJobTaskCounts(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchTaskCountsResult> GetJobTaskCounts(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetJobTaskCountsAsync(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchTaskCountsResult>> GetJobTaskCountsAsync(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetNode(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchNode> GetNode(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetNodeAsync(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchNode>> GetNodeAsync(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetNodeExtension(string poolId, string nodeId, string extensionName, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchNodeVMExtension> GetNodeExtension(string poolId, string nodeId, string extensionName, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetNodeExtensionAsync(string poolId, string nodeId, string extensionName, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchNodeVMExtension>> GetNodeExtensionAsync(string poolId, string nodeId, string extensionName, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetNodeExtensions(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchNodeVMExtension> GetNodeExtensions(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetNodeExtensionsAsync(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchNodeVMExtension> GetNodeExtensionsAsync(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetNodeFile(string poolId, string nodeId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, string ocpRange, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<System.BinaryData> GetNodeFile(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, string ocpRange = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetNodeFileAsync(string poolId, string nodeId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, string ocpRange, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<System.BinaryData>> GetNodeFileAsync(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, string ocpRange = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchFileProperties> GetNodeFileProperties(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchFileProperties>> GetNodeFilePropertiesAsync(string poolId, string nodeId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetNodeFiles(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchNodeFile> GetNodeFiles(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetNodeFilesAsync(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchNodeFile> GetNodeFilesAsync(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetNodeRemoteLoginSettings(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchNodeRemoteLoginSettings> GetNodeRemoteLoginSettings(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetNodeRemoteLoginSettingsAsync(string poolId, string nodeId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>> GetNodeRemoteLoginSettingsAsync(string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetNodes(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchNode> GetNodes(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetNodesAsync(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchNode> GetNodesAsync(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetPool(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchPool> GetPool(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetPoolAsync(string poolId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchPool>> GetPoolAsync(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetPoolNodeCounts(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchPoolNodeCounts> GetPoolNodeCounts(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetPoolNodeCountsAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchPoolNodeCounts> GetPoolNodeCountsAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetPools(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchPool> GetPools(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetPoolsAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchPool> GetPoolsAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetPoolUsageMetrics(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, System.DateTimeOffset? starttime, System.DateTimeOffset? endtime, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchPoolUsageMetrics> GetPoolUsageMetrics(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.DateTimeOffset? starttime = default(System.DateTimeOffset?), System.DateTimeOffset? endtime = default(System.DateTimeOffset?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetPoolUsageMetricsAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, System.DateTimeOffset? starttime, System.DateTimeOffset? endtime, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchPoolUsageMetrics> GetPoolUsageMetricsAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), System.DateTimeOffset? starttime = default(System.DateTimeOffset?), System.DateTimeOffset? endtime = default(System.DateTimeOffset?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetSubTasks(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchSubtask> GetSubTasks(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetSubTasksAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, System.Collections.Generic.IEnumerable<string> select, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchSubtask> GetSubTasksAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> select = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetSupportedImages(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchSupportedImage> GetSupportedImages(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetSupportedImagesAsync(System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchSupportedImage> GetSupportedImagesAsync(System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetTask(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchTask> GetTask(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetTaskAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchTask>> GetTaskAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetTaskFile(string jobId, string taskId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, string ocpRange, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<System.BinaryData> GetTaskFile(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, string ocpRange = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetTaskFileAsync(string jobId, string taskId, string filePath, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, string ocpRange, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<System.BinaryData>> GetTaskFileAsync(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, string ocpRange = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.BatchFileProperties> GetTaskFileProperties(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.BatchFileProperties>> GetTaskFilePropertiesAsync(string jobId, string taskId, string filePath, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetTaskFiles(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchNodeFile> GetTaskFiles(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetTaskFilesAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, bool? recursive, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchNodeFile> GetTaskFilesAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, bool? recursive = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetTasks(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Compute.Batch.BatchTask> GetTasks(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetTasksAsync(string jobId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, int? maxResults, string filter, System.Collections.Generic.IEnumerable<string> select, System.Collections.Generic.IEnumerable<string> expand, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Compute.Batch.BatchTask> GetTasksAsync(string jobId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), int? maxResults = default(int?), string filter = null, System.Collections.Generic.IEnumerable<string> select = null, System.Collections.Generic.IEnumerable<string> expand = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> JobScheduleExists(string jobScheduleId, System.TimeSpan? timeOut = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> JobScheduleExistsAsync(string jobScheduleId, System.TimeSpan? timeOut = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response<bool> PoolExists(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> PoolExistsAsync(string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response ReactivateTask(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response ReactivateTask(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReactivateTaskAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReactivateTaskAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.RebootNodeOperation RebootNode(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeRebootOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.RebootNodeOperation> RebootNodeAsync(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeRebootOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.ReimageNodeOperation ReimageNode(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeReimageOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.ReimageNodeOperation> ReimageNodeAsync(Azure.WaitUntil waitUntil, string poolId, string nodeId, Azure.Compute.Batch.BatchNodeReimageOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.RemoveNodesOperation RemoveNodes(Azure.WaitUntil waitUntil, string poolId, Azure.Compute.Batch.BatchNodeRemoveOptions removeOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.RemoveNodesOperation> RemoveNodesAsync(Azure.WaitUntil waitUntil, string poolId, Azure.Compute.Batch.BatchNodeRemoveOptions removeOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplaceJob(string jobId, Azure.Compute.Batch.BatchJob job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplaceJob(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceJobAsync(string jobId, Azure.Compute.Batch.BatchJob job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceJobAsync(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response ReplaceJobSchedule(string jobScheduleId, Azure.Compute.Batch.BatchJobSchedule jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplaceJobSchedule(string jobScheduleId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceJobScheduleAsync(string jobScheduleId, Azure.Compute.Batch.BatchJobSchedule jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceJobScheduleAsync(string jobScheduleId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response ReplaceNodeUser(string poolId, string nodeId, string userName, Azure.Compute.Batch.BatchNodeUserUpdateOptions updateOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplaceNodeUser(string poolId, string nodeId, string userName, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceNodeUserAsync(string poolId, string nodeId, string userName, Azure.Compute.Batch.BatchNodeUserUpdateOptions updateOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceNodeUserAsync(string poolId, string nodeId, string userName, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response ReplacePoolProperties(string poolId, Azure.Compute.Batch.BatchPoolReplaceOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplacePoolProperties(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplacePoolPropertiesAsync(string poolId, Azure.Compute.Batch.BatchPoolReplaceOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplacePoolPropertiesAsync(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response ReplaceTask(string jobId, string taskId, Azure.Compute.Batch.BatchTask task, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response ReplaceTask(string jobId, string taskId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceTaskAsync(string jobId, string taskId, Azure.Compute.Batch.BatchTask task, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> ReplaceTaskAsync(string jobId, string taskId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Compute.Batch.ResizePoolOperation ResizePool(Azure.WaitUntil waitUntil, string poolId, Azure.Compute.Batch.BatchPoolResizeOptions resizeOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.ResizePoolOperation> ResizePoolAsync(Azure.WaitUntil waitUntil, string poolId, Azure.Compute.Batch.BatchPoolResizeOptions resizeOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.StartNodeOperation StartNode(Azure.WaitUntil waitUntil, string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.StartNodeOperation> StartNodeAsync(Azure.WaitUntil waitUntil, string poolId, string nodeId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.StopPoolResizeOperation StopPoolResize(Azure.WaitUntil waitUntil, string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.StopPoolResizeOperation> StopPoolResizeAsync(Azure.WaitUntil waitUntil, string poolId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.TerminateJobOperation TerminateJob(Azure.WaitUntil waitUntil, string jobId, Azure.Compute.Batch.BatchJobTerminateOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.TerminateJobOperation> TerminateJobAsync(Azure.WaitUntil waitUntil, string jobId, Azure.Compute.Batch.BatchJobTerminateOptions options = null, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Compute.Batch.TerminateJobScheduleOperation TerminateJobSchedule(Azure.WaitUntil waitUntil, string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Compute.Batch.TerminateJobScheduleOperation> TerminateJobScheduleAsync(Azure.WaitUntil waitUntil, string jobScheduleId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpDate = default(System.DateTimeOffset?), bool? force = default(bool?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response TerminateTask(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response TerminateTask(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> TerminateTaskAsync(string jobId, string taskId, System.TimeSpan? timeout, System.DateTimeOffset? requestDate, Azure.RequestConditions requestConditions, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> TerminateTaskAsync(string jobId, string taskId, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response UpdateJob(string jobId, Azure.Compute.Batch.BatchJobUpdateOptions job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response UpdateJob(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdateJobAsync(string jobId, Azure.Compute.Batch.BatchJobUpdateOptions job, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdateJobAsync(string jobId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response UpdateJobSchedule(string jobScheduleId, Azure.Compute.Batch.BatchJobScheduleUpdateOptions jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response UpdateJobSchedule(string jobScheduleId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdateJobScheduleAsync(string jobScheduleId, Azure.Compute.Batch.BatchJobScheduleUpdateOptions jobSchedule, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdateJobScheduleAsync(string jobScheduleId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response UpdatePool(string poolId, Azure.Compute.Batch.BatchPoolUpdateOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response UpdatePool(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdatePoolAsync(string poolId, Azure.Compute.Batch.BatchPoolUpdateOptions pool, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? ocpdate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UpdatePoolAsync(string poolId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestConditions requestConditions = null, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Response<Azure.Compute.Batch.UploadBatchServiceLogsResult> UploadNodeLogs(string poolId, string nodeId, Azure.Compute.Batch.UploadBatchServiceLogsOptions uploadOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response UploadNodeLogs(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Compute.Batch.UploadBatchServiceLogsResult>> UploadNodeLogsAsync(string poolId, string nodeId, Azure.Compute.Batch.UploadBatchServiceLogsOptions uploadOptions, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> UploadNodeLogsAsync(string poolId, string nodeId, Azure.Core.RequestContent content, System.TimeSpan? timeout = default(System.TimeSpan?), System.DateTimeOffset? requestDate = default(System.DateTimeOffset?), Azure.RequestContext context = null) { throw null; }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public static partial class BatchClientHostExtensions
    {
        public static System.ClientModel.Primitives.IClientBuilder AddBatchClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddBatchClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName, System.Action<Azure.Compute.Batch.BatchClientSettings> configureSettings) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedBatchClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedBatchClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName, System.Action<Azure.Compute.Batch.BatchClientSettings> configureSettings) { throw null; }
    }
    public partial class BatchClientOptions : Azure.Core.ClientOptions
    {
        public BatchClientOptions(Azure.Compute.Batch.BatchClientOptions.ServiceVersion version = Azure.Compute.Batch.BatchClientOptions.ServiceVersion.V2026_10_01) { }
        public Azure.Compute.Batch.BatchAudience? Audience { get { throw null; } set { } }
        public enum ServiceVersion
        {
            V2025_06_01 = 1,
            V2026_10_01 = 2,
        }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public partial class BatchClientSettings : System.ClientModel.Primitives.ClientSettings
    {
        public BatchClientSettings() { }
        public System.Uri Endpoint { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchClientOptions Options { get { throw null; } set { } }
        protected override void BindCore(Microsoft.Extensions.Configuration.IConfigurationSection section) { }
    }
    public partial class BatchContainerConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchContainerConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchContainerConfiguration>
    {
        public BatchContainerConfiguration() { }
        public BatchContainerConfiguration(Azure.Compute.Batch.ContainerType type) { }
        public System.Collections.Generic.IList<string> ContainerImageNames { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ContainerRegistryReference> ContainerRegistries { get { throw null; } }
        public Azure.Compute.Batch.ContainerType Type { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchContainerConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchContainerConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchContainerConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchContainerConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchContainerConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchContainerConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchContainerConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchContainerConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchContainerConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchCreateTaskCollectionResult : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>
    {
        internal BatchCreateTaskCollectionResult() { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchTaskCreateResult> Results { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchCreateTaskCollectionResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchCreateTaskCollectionResult (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchCreateTaskCollectionResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchCreateTaskCollectionResult System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchCreateTaskCollectionResult System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchCreateTaskCollectionResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchDiffDiskSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchDiffDiskSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchDiffDiskSettings>
    {
        public BatchDiffDiskSettings() { }
        public Azure.Compute.Batch.DiffDiskPlacement? Placement { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchDiffDiskSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchDiffDiskSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchDiffDiskSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchDiffDiskSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchDiffDiskSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchDiffDiskSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchDiffDiskSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchDiffDiskSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchDiffDiskSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchError : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchError>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchError>
    {
        internal BatchError() { }
        public string Code { get { throw null; } }
        public Azure.Compute.Batch.BatchErrorMessage Message { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchErrorDetail> Values { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchError (Azure.Response result) { throw null; }
        protected virtual Azure.Compute.Batch.BatchError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchError System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchError System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchErrorCode
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchErrorCode(string value) { throw null; }
        public static Azure.Compute.Batch.BatchErrorCode AccountAlreadyExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ActiveJobAndScheduleQuotaReached { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode AddTaskCollectionTerminated { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ApplicationNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode AuthenticationFailed { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode AutoScaleFormulaTooLong { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode AutoScaleTooManyRequestsToEnable { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode AutoScalingFormulaSyntaxError { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CanOnlyBeRunOnceFailure { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CertificateBeingDeleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CertificateExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CertificateNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CertificateStateActive { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode CertificateStateDeleteFailed { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ConditionNotMet { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode EmptyMetadataKey { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode FileNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode HostInformationNotPresent { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InsufficientAccountPermissions { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InternalError { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidApplicationPackageReferences { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidAuthenticationInfo { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidAutoScalingSettings { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidCertificateReferences { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidConstraintValue { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidHeaderValue { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidHttpVerb { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidInput { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidMetadata { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidPropertyValue { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidQueryParameterValue { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidRange { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidRequestBody { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidRestAPIForAccountSetting { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode InvalidUri { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode IOError { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobBeingDeleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobBeingTerminated { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobCompleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobDisabled { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobNotActive { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobPreparationTaskNotRunOnNode { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobPreparationTaskNotSpecified { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobReleaseTaskNotRunOnNode { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobReleaseTaskNotSpecified { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleBeingDeleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleBeingTerminated { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleCompleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleDisabled { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobScheduleWithSameIdExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode JobWithSameIdExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MetadataTooLarge { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MissingContentLengthHeader { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MissingRequiredHeader { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MissingRequiredProperty { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MissingRequiredQueryParameter { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MultipleConditionHeadersNotSupported { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode MultipleParallelRequestsHitUnexpectedErrors { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeAlreadyInTargetSchedulingState { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeBeingCreated { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeBeingRebooted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeBeingReimaged { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeBeingStarted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeCountsMismatch { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeStateUnusable { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeUserExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NodeUserNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode NotImplemented { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OperationInvalidForCurrentState { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OperationTimedOut { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OSVersionDisabled { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OSVersionExpired { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OSVersionNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OutOfRangeInput { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OutOfRangePriority { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode OutOfRangeQueryParameterValue { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PathNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolBeingCreated { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolBeingDeleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolBeingResized { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolNotEligibleForOSVersionUpgrade { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolQuotaReached { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode PoolVersionEqualsUpgradeVersion { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode RequestBodyTooLarge { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode RequestUrlFailedToParse { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ResourceAlreadyExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ResourceNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ResourceTypeMismatch { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode ServerBusy { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode StorageAccountNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskCompleted { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskDependenciesNotSpecifiedOnJob { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskDependencyListTooLong { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskDependencyRangesTooLong { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskExists { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskFilesCleanedup { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskFilesUnavailable { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskIdSameAsJobPreparationTask { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskIdSameAsJobReleaseTask { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TaskNotFound { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode TooManyRequests { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedConstraint { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedHeader { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedHttpVerb { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedHttpVersion { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedProperty { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedQueryParameter { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorCode UnsupportedRequestVersion { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchErrorCode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchErrorCode left, Azure.Compute.Batch.BatchErrorCode right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchErrorCode (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchErrorCode left, Azure.Compute.Batch.BatchErrorCode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchErrorDetail : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorDetail>
    {
        internal BatchErrorDetail() { }
        public string Key { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchErrorDetail JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchErrorDetail PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchErrorDetail System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchErrorDetail System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchErrorMessage : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorMessage>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorMessage>
    {
        internal BatchErrorMessage() { }
        public string Lang { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchErrorMessage JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchErrorMessage PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchErrorMessage System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorMessage>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchErrorMessage>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchErrorMessage System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorMessage>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorMessage>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchErrorMessage>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchErrorSourceCategory : System.IEquatable<Azure.Compute.Batch.BatchErrorSourceCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchErrorSourceCategory(string value) { throw null; }
        public static Azure.Compute.Batch.BatchErrorSourceCategory ServerError { get { throw null; } }
        public static Azure.Compute.Batch.BatchErrorSourceCategory UserError { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchErrorSourceCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchErrorSourceCategory left, Azure.Compute.Batch.BatchErrorSourceCategory right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchErrorSourceCategory (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchErrorSourceCategory? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchErrorSourceCategory left, Azure.Compute.Batch.BatchErrorSourceCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchException : System.Exception
    {
        public BatchException(Azure.Compute.Batch.RequestInformation requestInformation, string message, System.Exception inner) { }
        public Azure.Compute.Batch.RequestInformation RequestInformation { get { throw null; } }
        public override string ToString() { throw null; }
    }
    public partial class BatchFileProperties
    {
        internal BatchFileProperties() { }
        public System.DateTime CreationTime { get { throw null; } }
        public System.Uri FileUri { get { throw null; } }
        public bool IsDirectory { get { throw null; } }
        public string Mode { get { throw null; } }
    }
    public partial class BatchInboundNatPool : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchInboundNatPool>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchInboundNatPool>
    {
        public BatchInboundNatPool(string name, Azure.Compute.Batch.InboundEndpointProtocol protocol, int backendPort, int frontendPortRangeStart, int frontendPortRangeEnd) { }
        public int BackendPort { get { throw null; } set { } }
        public int FrontendPortRangeEnd { get { throw null; } set { } }
        public int FrontendPortRangeStart { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.NetworkSecurityGroupRule> NetworkSecurityGroupRules { get { throw null; } }
        public Azure.Compute.Batch.InboundEndpointProtocol Protocol { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchInboundNatPool JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchInboundNatPool PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchInboundNatPool System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchInboundNatPool>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchInboundNatPool>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchInboundNatPool System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchInboundNatPool>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchInboundNatPool>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchInboundNatPool>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJob : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJob>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJob>
    {
        public BatchJob(Azure.Compute.Batch.BatchPoolInfo poolInfo) { }
        public bool? AllowTaskPreemption { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchAllTasksCompleteMode? AllTasksCompleteMode { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.EnvironmentSetting> CommonEnvironmentSettings { get { throw null; } }
        public Azure.Compute.Batch.BatchJobConstraints Constraints { get { throw null; } set { } }
        public System.DateTimeOffset CreationTime { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public Azure.ETag ETag { get { throw null; } }
        public Azure.Compute.Batch.BatchJobExecutionInfo ExecutionInfo { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.BatchJobManagerTask JobManagerTask { get { throw null; } }
        public Azure.Compute.Batch.BatchJobPreparationTask JobPreparationTask { get { throw null; } }
        public Azure.Compute.Batch.BatchJobReleaseTask JobReleaseTask { get { throw null; } }
        public Azure.Compute.Batch.BatchJobStatistics JobStatistics { get { throw null; } }
        public System.DateTimeOffset LastModified { get { throw null; } }
        public int? MaxParallelTasks { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobNetworkConfiguration NetworkConfiguration { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolInfo PoolInfo { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobState? PreviousState { get { throw null; } }
        public System.DateTimeOffset? PreviousStateTransitionTime { get { throw null; } }
        public int? Priority { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobState State { get { throw null; } }
        public System.DateTimeOffset StateTransitionTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureMode? TaskFailureMode { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public bool? UsesTaskDependencies { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJob JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchJob (Azure.Response response) { throw null; }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJob batchJob) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJob PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJob System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJob>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJob>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJob System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJob>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJob>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJob>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobActionKind : System.IEquatable<Azure.Compute.Batch.BatchJobActionKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobActionKind(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobActionKind Disable { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobActionKind None { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobActionKind Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobActionKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobActionKind left, Azure.Compute.Batch.BatchJobActionKind right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobActionKind (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobActionKind? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobActionKind left, Azure.Compute.Batch.BatchJobActionKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobConstraints : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobConstraints>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobConstraints>
    {
        public BatchJobConstraints() { }
        public int? MaxTaskRetryCount { get { throw null; } set { } }
        public System.TimeSpan? MaxWallClockTime { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobConstraints JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobConstraints PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobConstraints System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobConstraints>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobConstraints>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobConstraints System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobConstraints>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobConstraints>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobConstraints>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobCreateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobCreateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobCreateOptions>
    {
        public BatchJobCreateOptions(string id, Azure.Compute.Batch.BatchPoolInfo poolInfo) { }
        public bool? AllowTaskPreemption { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchAllTasksCompleteMode? AllTasksCompleteMode { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> CommonEnvironmentSettings { get { throw null; } }
        public Azure.Compute.Batch.BatchJobConstraints Constraints { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.BatchJobManagerTask JobManagerTask { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobPreparationTask JobPreparationTask { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobReleaseTask JobReleaseTask { get { throw null; } set { } }
        public int? MaxParallelTasks { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobNetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolInfo PoolInfo { get { throw null; } }
        public int? Priority { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskFailureMode? TaskFailureMode { get { throw null; } set { } }
        public bool? UsesTaskDependencies { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobCreateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobCreateOptions batchJobCreateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobCreateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobCreateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobCreateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobCreateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobCreateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobCreateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobCreateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobCreateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobDefaultOrder : System.IEquatable<Azure.Compute.Batch.BatchJobDefaultOrder>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobDefaultOrder(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobDefaultOrder CreationTime { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobDefaultOrder None { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobDefaultOrder other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobDefaultOrder left, Azure.Compute.Batch.BatchJobDefaultOrder right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobDefaultOrder (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobDefaultOrder? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobDefaultOrder left, Azure.Compute.Batch.BatchJobDefaultOrder right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobDisableOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobDisableOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobDisableOptions>
    {
        public BatchJobDisableOptions(Azure.Compute.Batch.DisableBatchJobOption jobOption) { }
        public Azure.Compute.Batch.DisableBatchJobOption JobOption { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobDisableOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobDisableOptions batchJobDisableOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobDisableOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobDisableOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobDisableOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobDisableOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobDisableOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobDisableOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobDisableOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobDisableOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobExecutionInfo>
    {
        internal BatchJobExecutionInfo() { }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public string PoolId { get { throw null; } }
        public Azure.Compute.Batch.BatchJobSchedulingError SchedulingError { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public string TerminationReason { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobManagerTask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobManagerTask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobManagerTask>
    {
        public BatchJobManagerTask() { }
        public BatchJobManagerTask(string id, string commandLine) { }
        public bool? AllowLowPriorityNode { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public string CommandLine { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskConstraints Constraints { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public string Id { get { throw null; } set { } }
        public bool? KillJobOnCompletion { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.OutputFile> OutputFiles { get { throw null; } }
        public int? RequiredSlots { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public bool? RunExclusive { get { throw null; } set { } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobManagerTask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobManagerTask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobManagerTask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobManagerTask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobManagerTask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobManagerTask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobManagerTask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobManagerTask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobManagerTask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobNetworkConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>
    {
        public BatchJobNetworkConfiguration() { }
        public BatchJobNetworkConfiguration(string subnetId) { }
        public bool? SkipWithdrawFromVnet { get { throw null; } set { } }
        public string SubnetId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobNetworkConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobNetworkConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobNetworkConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobNetworkConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobNetworkConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobPreparationAndReleaseTaskStatus : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>
    {
        internal BatchJobPreparationAndReleaseTaskStatus() { }
        public Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo JobPreparationTaskExecutionInfo { get { throw null; } }
        public Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo JobReleaseTaskExecutionInfo { get { throw null; } }
        public string NodeId { get { throw null; } }
        public System.Uri NodeUri { get { throw null; } }
        public string PoolId { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobPreparationTask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTask>
    {
        public BatchJobPreparationTask() { }
        public BatchJobPreparationTask(string commandLine) { }
        public string CommandLine { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskConstraints Constraints { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public string Id { get { throw null; } set { } }
        public bool? RerunOnNodeRebootAfterSuccess { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } set { } }
        public bool? WaitForSuccess { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobPreparationTask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobPreparationTask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobPreparationTask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobPreparationTask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobPreparationTaskExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>
    {
        internal BatchJobPreparationTaskExecutionInfo() { }
        public Azure.Compute.Batch.BatchTaskContainerExecutionInfo ContainerInfo { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureInfo FailureInfo { get { throw null; } }
        public System.DateTimeOffset? LastRetryTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionResult? Result { get { throw null; } }
        public int RetryCount { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public Azure.Compute.Batch.BatchJobPreparationTaskState State { get { throw null; } }
        public string TaskRootDirectory { get { throw null; } }
        public System.Uri TaskRootDirectoryUri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobPreparationTaskState : System.IEquatable<Azure.Compute.Batch.BatchJobPreparationTaskState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobPreparationTaskState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobPreparationTaskState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobPreparationTaskState Running { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobPreparationTaskState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobPreparationTaskState left, Azure.Compute.Batch.BatchJobPreparationTaskState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobPreparationTaskState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobPreparationTaskState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobPreparationTaskState left, Azure.Compute.Batch.BatchJobPreparationTaskState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobReleaseTask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTask>
    {
        public BatchJobReleaseTask() { }
        public BatchJobReleaseTask(string commandLine) { }
        public string CommandLine { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public string Id { get { throw null; } set { } }
        public System.TimeSpan? MaxWallClockTime { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public System.TimeSpan? RetentionTime { get { throw null; } set { } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobReleaseTask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobReleaseTask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobReleaseTask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobReleaseTask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobReleaseTaskExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>
    {
        internal BatchJobReleaseTaskExecutionInfo() { }
        public Azure.Compute.Batch.BatchTaskContainerExecutionInfo ContainerInfo { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureInfo FailureInfo { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionResult? Result { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public Azure.Compute.Batch.BatchJobReleaseTaskState State { get { throw null; } }
        public string TaskRootDirectory { get { throw null; } }
        public System.Uri TaskRootDirectoryUri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobReleaseTaskState : System.IEquatable<Azure.Compute.Batch.BatchJobReleaseTaskState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobReleaseTaskState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobReleaseTaskState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobReleaseTaskState Running { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobReleaseTaskState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobReleaseTaskState left, Azure.Compute.Batch.BatchJobReleaseTaskState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobReleaseTaskState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobReleaseTaskState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobReleaseTaskState left, Azure.Compute.Batch.BatchJobReleaseTaskState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobSchedule : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedule>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedule>
    {
        public BatchJobSchedule(Azure.Compute.Batch.BatchJobSpecification jobSpecification) { }
        public System.DateTimeOffset CreationTime { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public Azure.ETag ETag { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleExecutionInfo ExecutionInfo { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleStatistics JobScheduleStatistics { get { throw null; } }
        public Azure.Compute.Batch.BatchJobSpecification JobSpecification { get { throw null; } set { } }
        public System.DateTimeOffset LastModified { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleState? PreviousState { get { throw null; } }
        public System.DateTimeOffset? PreviousStateTransitionTime { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleConfiguration Schedule { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobScheduleState State { get { throw null; } }
        public System.DateTimeOffset StateTransitionTime { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobSchedule JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchJobSchedule (Azure.Response response) { throw null; }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobSchedule batchJobSchedule) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobSchedule PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobSchedule System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedule>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedule>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobSchedule System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedule>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedule>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedule>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobScheduleConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>
    {
        public BatchJobScheduleConfiguration() { }
        public System.DateTimeOffset? DoNotRunAfter { get { throw null; } set { } }
        public System.DateTimeOffset? DoNotRunBefore { get { throw null; } set { } }
        public System.TimeSpan? RecurrenceInterval { get { throw null; } set { } }
        public System.TimeSpan? StartWindow { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobScheduleConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobScheduleConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobScheduleConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobScheduleConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobScheduleCreateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>
    {
        public BatchJobScheduleCreateOptions(string id, Azure.Compute.Batch.BatchJobScheduleConfiguration schedule, Azure.Compute.Batch.BatchJobSpecification jobSpecification) { }
        public string DisplayName { get { throw null; } set { } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.BatchJobSpecification JobSpecification { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleConfiguration Schedule { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobScheduleCreateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobScheduleCreateOptions batchJobScheduleCreateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobScheduleCreateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobScheduleCreateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobScheduleCreateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleCreateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobScheduleExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>
    {
        internal BatchJobScheduleExecutionInfo() { }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public System.DateTimeOffset? NextRunTime { get { throw null; } }
        public Azure.Compute.Batch.RecentBatchJob RecentJob { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobScheduleExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobScheduleExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobScheduleExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobScheduleExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobScheduleState : System.IEquatable<Azure.Compute.Batch.BatchJobScheduleState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobScheduleState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleState Active { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobScheduleState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobScheduleState Deleting { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobScheduleState Disabled { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobScheduleState Terminating { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobScheduleState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobScheduleState left, Azure.Compute.Batch.BatchJobScheduleState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobScheduleState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobScheduleState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobScheduleState left, Azure.Compute.Batch.BatchJobScheduleState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobScheduleStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleStatistics>
    {
        internal BatchJobScheduleStatistics() { }
        public System.TimeSpan Duration { get { throw null; } }
        public long FailedTasksCount { get { throw null; } }
        public System.TimeSpan KernelCpuTime { get { throw null; } }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public float ReadIoGiB { get { throw null; } }
        public long ReadIops { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public long SucceededTasksCount { get { throw null; } }
        public long TaskRetriesCount { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public System.TimeSpan UserCpuTime { get { throw null; } }
        public System.TimeSpan WaitTime { get { throw null; } }
        public float WriteIoGiB { get { throw null; } }
        public long WriteIops { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobScheduleStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobScheduleStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobScheduleStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobScheduleStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobScheduleUpdateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>
    {
        public BatchJobScheduleUpdateOptions() { }
        public Azure.Compute.Batch.BatchJobSpecification JobSpecification { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobScheduleConfiguration Schedule { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobScheduleUpdateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobScheduleUpdateOptions batchJobScheduleUpdateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobScheduleUpdateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobScheduleUpdateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobScheduleUpdateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobScheduleUpdateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobSchedulingError : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedulingError>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedulingError>
    {
        internal BatchJobSchedulingError() { }
        public Azure.Compute.Batch.BatchErrorSourceCategory Category { get { throw null; } }
        public string Code { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchNameValuePair> Details { get { throw null; } }
        public string Message { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobSchedulingError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobSchedulingError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobSchedulingError System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedulingError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSchedulingError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobSchedulingError System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedulingError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedulingError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSchedulingError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobSpecification : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSpecification>
    {
        public BatchJobSpecification() { }
        public BatchJobSpecification(Azure.Compute.Batch.BatchPoolInfo poolInfo) { }
        public bool? AllowTaskPreemption { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchAllTasksCompleteMode? AllTasksCompleteMode { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> CommonEnvironmentSettings { get { throw null; } }
        public Azure.Compute.Batch.BatchJobConstraints Constraints { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobManagerTask JobManagerTask { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobPreparationTask JobPreparationTask { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobReleaseTask JobReleaseTask { get { throw null; } set { } }
        public int? MaxParallelTasks { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobNetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolInfo PoolInfo { get { throw null; } set { } }
        public int? Priority { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskFailureMode? TaskFailureMode { get { throw null; } set { } }
        public bool? UsesTaskDependencies { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobSpecification System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobSpecification System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchJobState : System.IEquatable<Azure.Compute.Batch.BatchJobState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchJobState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchJobState Active { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Deleting { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Disabled { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Disabling { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Enabling { get { throw null; } }
        public static Azure.Compute.Batch.BatchJobState Terminating { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchJobState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchJobState left, Azure.Compute.Batch.BatchJobState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchJobState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchJobState left, Azure.Compute.Batch.BatchJobState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchJobStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobStatistics>
    {
        internal BatchJobStatistics() { }
        public long FailedTasksCount { get { throw null; } }
        public System.TimeSpan KernelCpuTime { get { throw null; } }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public float ReadIoGiB { get { throw null; } }
        public long ReadIops { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public long SucceededTasksCount { get { throw null; } }
        public long TaskRetriesCount { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public System.TimeSpan UserCpuTime { get { throw null; } }
        public System.TimeSpan WaitTime { get { throw null; } }
        public System.TimeSpan WallClockTime { get { throw null; } }
        public float WriteIoGiB { get { throw null; } }
        public long WriteIops { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchJobStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchJobStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobTerminateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobTerminateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobTerminateOptions>
    {
        public BatchJobTerminateOptions() { }
        public string TerminationReason { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobTerminateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobTerminateOptions batchJobTerminateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobTerminateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobTerminateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobTerminateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobTerminateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobTerminateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobTerminateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobTerminateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobTerminateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchJobUpdateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobUpdateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobUpdateOptions>
    {
        public BatchJobUpdateOptions() { }
        public bool? AllowTaskPreemption { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchAllTasksCompleteMode? AllTasksCompleteMode { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobConstraints Constraints { get { throw null; } set { } }
        public int? MaxParallelTasks { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchJobNetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolInfo PoolInfo { get { throw null; } set { } }
        public int? Priority { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchJobUpdateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchJobUpdateOptions batchJobUpdateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchJobUpdateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchJobUpdateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobUpdateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchJobUpdateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchJobUpdateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobUpdateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobUpdateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchJobUpdateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchMetadataItem : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchMetadataItem>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchMetadataItem>
    {
        public BatchMetadataItem(string name, string value) { }
        public string Name { get { throw null; } set { } }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchMetadataItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchMetadataItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchMetadataItem System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchMetadataItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchMetadataItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchMetadataItem System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchMetadataItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchMetadataItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchMetadataItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNameValuePair : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNameValuePair>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNameValuePair>
    {
        internal BatchNameValuePair() { }
        public string Name { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNameValuePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNameValuePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNameValuePair System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNameValuePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNameValuePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNameValuePair System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNameValuePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNameValuePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNameValuePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNode : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNode>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNode>
    {
        internal BatchNode() { }
        public string AffinityId { get { throw null; } }
        public System.DateTimeOffset AllocationTime { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeEndpointConfiguration EndpointConfiguration { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.BatchNodeError> Errors { get { throw null; } }
        public string Id { get { throw null; } }
        public System.Net.IPAddress IpAddress { get { throw null; } }
        public System.Net.IPAddress Ipv6Address { get { throw null; } }
        public bool? IsDedicated { get { throw null; } }
        public System.DateTimeOffset LastBootTime { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeAgentInfo NodeAgentInfo { get { throw null; } }
        public System.Net.IPAddress PublicIPAddress { get { throw null; } }
        public System.Net.IPAddress PublicIPv6Address { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.BatchTaskInfo> RecentTasks { get { throw null; } }
        public int? RunningTasksCount { get { throw null; } }
        public int? RunningTaskSlotsCount { get { throw null; } }
        public Azure.Compute.Batch.SchedulingState? SchedulingState { get { throw null; } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } }
        public Azure.Compute.Batch.BatchStartTaskInfo StartTaskInfo { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeState State { get { throw null; } }
        public System.DateTimeOffset StateTransitionTime { get { throw null; } }
        public int TotalTasksRun { get { throw null; } }
        public int? TotalTasksSucceeded { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineInfo VirtualMachineInfo { get { throw null; } }
        public string VmSize { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNode JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchNode (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNode PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNode System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNode>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNode>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNode System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNode>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNode>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNode>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeAgentInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeAgentInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeAgentInfo>
    {
        internal BatchNodeAgentInfo() { }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public string Version { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeAgentInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeAgentInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeAgentInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeAgentInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeAgentInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeAgentInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeAgentInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeAgentInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeAgentInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeCounts : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeCounts>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeCounts>
    {
        internal BatchNodeCounts() { }
        public int Creating { get { throw null; } }
        public int Deallocated { get { throw null; } }
        public int Deallocating { get { throw null; } }
        public int Idle { get { throw null; } }
        public int LeavingPool { get { throw null; } }
        public int Offline { get { throw null; } }
        public int Preempted { get { throw null; } }
        public int Rebooting { get { throw null; } }
        public int Reimaging { get { throw null; } }
        public int Running { get { throw null; } }
        public int Starting { get { throw null; } }
        public int StartTaskFailed { get { throw null; } }
        public int Total { get { throw null; } }
        public int Unknown { get { throw null; } }
        public int Unusable { get { throw null; } }
        public int UpgradingOS { get { throw null; } }
        public int WaitingForStartTask { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeCounts JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeCounts PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeCounts System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeCounts>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeCounts>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeCounts System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeCounts>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeCounts>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeCounts>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeDeallocateOption : System.IEquatable<Azure.Compute.Batch.BatchNodeDeallocateOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeDeallocateOption(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeDeallocateOption Requeue { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocateOption RetainedData { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocateOption TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocateOption Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeDeallocateOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeDeallocateOption left, Azure.Compute.Batch.BatchNodeDeallocateOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDeallocateOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDeallocateOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeDeallocateOption left, Azure.Compute.Batch.BatchNodeDeallocateOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeDeallocateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>
    {
        public BatchNodeDeallocateOptions() { }
        public Azure.Compute.Batch.BatchNodeDeallocateOption? NodeDeallocateOption { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeDeallocateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeDeallocateOptions batchNodeDeallocateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeDeallocateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeDeallocateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeDeallocateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDeallocateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeDeallocationOption : System.IEquatable<Azure.Compute.Batch.BatchNodeDeallocationOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeDeallocationOption(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeDeallocationOption Requeue { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocationOption RetainedData { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocationOption TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDeallocationOption Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeDeallocationOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeDeallocationOption left, Azure.Compute.Batch.BatchNodeDeallocationOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDeallocationOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDeallocationOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeDeallocationOption left, Azure.Compute.Batch.BatchNodeDeallocationOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeDisableSchedulingOption : System.IEquatable<Azure.Compute.Batch.BatchNodeDisableSchedulingOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeDisableSchedulingOption(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeDisableSchedulingOption Requeue { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDisableSchedulingOption TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeDisableSchedulingOption Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeDisableSchedulingOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeDisableSchedulingOption left, Azure.Compute.Batch.BatchNodeDisableSchedulingOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDisableSchedulingOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeDisableSchedulingOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeDisableSchedulingOption left, Azure.Compute.Batch.BatchNodeDisableSchedulingOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeDisableSchedulingOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>
    {
        public BatchNodeDisableSchedulingOptions() { }
        public Azure.Compute.Batch.BatchNodeDisableSchedulingOption? NodeDisableSchedulingOption { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeDisableSchedulingOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeDisableSchedulingOptions batchNodeDisableSchedulingOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeDisableSchedulingOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeDisableSchedulingOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeDisableSchedulingOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeDisableSchedulingOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeEndpointConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>
    {
        internal BatchNodeEndpointConfiguration() { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.InboundEndpoint> InboundEndpoints { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeEndpointConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeEndpointConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeEndpointConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeEndpointConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeEndpointConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeError : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeError>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeError>
    {
        internal BatchNodeError() { }
        public string Code { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchNameValuePair> ErrorDetails { get { throw null; } }
        public string Message { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeError System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeError System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeFile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeFile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeFile>
    {
        internal BatchNodeFile() { }
        public bool? IsDirectory { get { throw null; } }
        public string Name { get { throw null; } }
        public Azure.Compute.Batch.FileProperties Properties { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeFile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeFile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeFile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeFile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeFile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeFile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeFile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeFile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeFile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeFillType : System.IEquatable<Azure.Compute.Batch.BatchNodeFillType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeFillType(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeFillType Pack { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeFillType Spread { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeFillType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeFillType left, Azure.Compute.Batch.BatchNodeFillType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeFillType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeFillType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeFillType left, Azure.Compute.Batch.BatchNodeFillType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeIdentityReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeIdentityReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeIdentityReference>
    {
        public BatchNodeIdentityReference() { }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeIdentityReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeIdentityReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeIdentityReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeIdentityReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeIdentityReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeIdentityReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeIdentityReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeIdentityReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeIdentityReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeInfo>
    {
        internal BatchNodeInfo() { }
        public string AffinityId { get { throw null; } }
        public string NodeId { get { throw null; } }
        public System.Uri NodeUri { get { throw null; } }
        public string PoolId { get { throw null; } }
        public string TaskRootDirectory { get { throw null; } }
        public System.Uri TaskRootDirectoryUri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodeInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodePlacementConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>
    {
        public BatchNodePlacementConfiguration() { }
        public Azure.Compute.Batch.BatchNodePlacementPolicyType? Policy { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodePlacementConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchNodePlacementConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodePlacementConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodePlacementConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodePlacementConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodePlacementPolicyType : System.IEquatable<Azure.Compute.Batch.BatchNodePlacementPolicyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodePlacementPolicyType(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodePlacementPolicyType Regional { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodePlacementPolicyType Zonal { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodePlacementPolicyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodePlacementPolicyType left, Azure.Compute.Batch.BatchNodePlacementPolicyType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodePlacementPolicyType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodePlacementPolicyType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodePlacementPolicyType left, Azure.Compute.Batch.BatchNodePlacementPolicyType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeRebootKind : System.IEquatable<Azure.Compute.Batch.BatchNodeRebootKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeRebootKind(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeRebootKind Requeue { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeRebootKind RetainedData { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeRebootKind TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeRebootKind Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeRebootKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeRebootKind left, Azure.Compute.Batch.BatchNodeRebootKind right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeRebootKind (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeRebootKind? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeRebootKind left, Azure.Compute.Batch.BatchNodeRebootKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeRebootOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRebootOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRebootOptions>
    {
        public BatchNodeRebootOptions() { }
        public Azure.Compute.Batch.BatchNodeRebootKind? NodeRebootKind { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeRebootOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeRebootOptions batchNodeRebootOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeRebootOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeRebootOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRebootOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRebootOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeRebootOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRebootOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRebootOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRebootOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeReimageOption : System.IEquatable<Azure.Compute.Batch.BatchNodeReimageOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeReimageOption(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeReimageOption Requeue { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeReimageOption RetainedData { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeReimageOption TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeReimageOption Terminate { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeReimageOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeReimageOption left, Azure.Compute.Batch.BatchNodeReimageOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeReimageOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeReimageOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeReimageOption left, Azure.Compute.Batch.BatchNodeReimageOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeReimageOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeReimageOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeReimageOptions>
    {
        public BatchNodeReimageOptions() { }
        public Azure.Compute.Batch.BatchNodeReimageOption? NodeReimageOption { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeReimageOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeReimageOptions batchNodeReimageOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeReimageOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeReimageOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeReimageOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeReimageOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeReimageOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeReimageOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeReimageOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeReimageOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeRemoteLoginSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>
    {
        internal BatchNodeRemoteLoginSettings() { }
        public System.Net.IPAddress Ipv6RemoteLoginIpAddress { get { throw null; } }
        public int? Ipv6RemoteLoginPort { get { throw null; } }
        public System.Net.IPAddress RemoteLoginIpAddress { get { throw null; } }
        public int RemoteLoginPort { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeRemoteLoginSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchNodeRemoteLoginSettings (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeRemoteLoginSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeRemoteLoginSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeRemoteLoginSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoteLoginSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeRemoveOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoveOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoveOptions>
    {
        public BatchNodeRemoveOptions(System.Collections.Generic.IEnumerable<string> nodeIds) { }
        public Azure.Compute.Batch.BatchNodeDeallocationOption? NodeDeallocationOption { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> NodeIds { get { throw null; } }
        public System.TimeSpan? ResizeTimeout { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeRemoveOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeRemoveOptions batchNodeRemoveOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeRemoveOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeRemoveOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoveOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeRemoveOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeRemoveOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoveOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoveOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeRemoveOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchNodeState : System.IEquatable<Azure.Compute.Batch.BatchNodeState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchNodeState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchNodeState Creating { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Deallocated { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Deallocating { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Idle { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState LeavingPool { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Offline { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Preempted { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Rebooting { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Reimaging { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Running { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Starting { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState StartTaskFailed { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Unknown { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState Unusable { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState UpgradingOS { get { throw null; } }
        public static Azure.Compute.Batch.BatchNodeState WaitingForStartTask { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchNodeState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchNodeState left, Azure.Compute.Batch.BatchNodeState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchNodeState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchNodeState left, Azure.Compute.Batch.BatchNodeState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchNodeUserCreateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>
    {
        public BatchNodeUserCreateOptions(string name) { }
        public System.DateTimeOffset? ExpiryTime { get { throw null; } set { } }
        public bool? IsAdmin { get { throw null; } set { } }
        public string Name { get { throw null; } }
        public string Password { get { throw null; } set { } }
        public string SshPublicKey { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeUserCreateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeUserCreateOptions batchNodeUserCreateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeUserCreateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeUserCreateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeUserCreateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserCreateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeUserUpdateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>
    {
        public BatchNodeUserUpdateOptions() { }
        public System.DateTimeOffset? ExpiryTime { get { throw null; } set { } }
        public string Password { get { throw null; } set { } }
        public string SshPublicKey { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchNodeUserUpdateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchNodeUserUpdateOptions batchNodeUserUpdateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeUserUpdateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeUserUpdateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeUserUpdateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeUserUpdateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchNodeVMExtension : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeVMExtension>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeVMExtension>
    {
        internal BatchNodeVMExtension() { }
        public Azure.Compute.Batch.VMExtensionInstanceView InstanceView { get { throw null; } }
        public string ProvisioningState { get { throw null; } }
        public Azure.Compute.Batch.VMExtension VmExtension { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchNodeVMExtension JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchNodeVMExtension (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchNodeVMExtension PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchNodeVMExtension System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeVMExtension>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchNodeVMExtension>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchNodeVMExtension System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeVMExtension>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeVMExtension>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchNodeVMExtension>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchOsDisk : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchOsDisk>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchOsDisk>
    {
        public BatchOsDisk() { }
        public Azure.Compute.Batch.CachingType? Caching { get { throw null; } set { } }
        public int? DiskSizeGB { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchDiffDiskSettings EphemeralOSDiskSettings { get { throw null; } set { } }
        public bool? IsWriteAcceleratorEnabled { get { throw null; } set { } }
        public Azure.Compute.Batch.ManagedDisk ManagedDisk { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchOsDisk JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchOsDisk PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchOsDisk System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchOsDisk>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchOsDisk>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchOsDisk System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchOsDisk>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchOsDisk>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchOsDisk>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPool : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPool>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPool>
    {
        internal BatchPool() { }
        public Azure.Compute.Batch.AllocationState? AllocationState { get { throw null; } }
        public System.DateTimeOffset? AllocationStateTransitionTime { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public System.TimeSpan? AutoScaleEvaluationInterval { get { throw null; } }
        public string AutoScaleFormula { get { throw null; } }
        public Azure.Compute.Batch.AutoScaleRun AutoScaleRun { get { throw null; } }
        public System.DateTimeOffset CreationTime { get { throw null; } }
        public int CurrentDedicatedNodes { get { throw null; } }
        public int CurrentLowPriorityNodes { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public bool? EnableAutoScale { get { throw null; } }
        public bool? EnableInterNodeCommunication { get { throw null; } }
        public Azure.ETag ETag { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolIdentity Identity { get { throw null; } }
        public System.DateTimeOffset LastModified { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.MountConfiguration> MountConfiguration { get { throw null; } }
        public Azure.Compute.Batch.NetworkConfiguration NetworkConfiguration { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolStatistics PoolStatistics { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.ResizeError> ResizeErrors { get { throw null; } }
        public System.TimeSpan? ResizeTimeout { get { throw null; } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolState State { get { throw null; } }
        public System.DateTimeOffset StateTransitionTime { get { throw null; } }
        public int? TargetDedicatedNodes { get { throw null; } }
        public int? TargetLowPriorityNodes { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskSchedulingPolicy TaskSchedulingPolicy { get { throw null; } }
        public int? TaskSlotsPerNode { get { throw null; } }
        public Azure.Compute.Batch.UpgradePolicy UpgradePolicy { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.UserAccount> UserAccounts { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration { get { throw null; } }
        public string VmSize { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineSkuProfile VmSkuProfile { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPool JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchPool (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPool PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPool System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPool>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPool>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPool System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPool>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPool>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPool>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolCreateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolCreateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolCreateOptions>
    {
        public BatchPoolCreateOptions(string id, string vmSize) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public System.TimeSpan? AutoScaleEvaluationInterval { get { throw null; } set { } }
        public string AutoScaleFormula { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public bool? EnableAutoScale { get { throw null; } set { } }
        public bool? EnableInterNodeCommunication { get { throw null; } set { } }
        public string Id { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.MountConfiguration> MountConfiguration { get { throw null; } }
        public Azure.Compute.Batch.NetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public System.TimeSpan? ResizeTimeout { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } set { } }
        public int? TargetDedicatedNodes { get { throw null; } set { } }
        public int? TargetLowPriorityNodes { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskSchedulingPolicy TaskSchedulingPolicy { get { throw null; } set { } }
        public int? TaskSlotsPerNode { get { throw null; } set { } }
        public Azure.Compute.Batch.UpgradePolicy UpgradePolicy { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.UserAccount> UserAccounts { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration { get { throw null; } set { } }
        public string VmSize { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineSkuProfile VmSkuProfile { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolCreateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolCreateOptions batchPoolCreateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolCreateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolCreateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolCreateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolCreateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolCreateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolCreateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolCreateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolCreateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolEnableAutoScaleOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>
    {
        public BatchPoolEnableAutoScaleOptions() { }
        public System.TimeSpan? AutoScaleEvaluationInterval { get { throw null; } set { } }
        public string AutoScaleFormula { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions batchPoolEnableAutoScaleOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolEndpointConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>
    {
        public BatchPoolEndpointConfiguration() { }
        public BatchPoolEndpointConfiguration(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchInboundNatPool> inboundNatPools) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchInboundNatPool> InboundNatPools { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolEndpointConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolEndpointConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolEndpointConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolEndpointConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEndpointConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolEvaluateAutoScaleOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>
    {
        public BatchPoolEvaluateAutoScaleOptions(string autoScaleFormula) { }
        public string AutoScaleFormula { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions batchPoolEvaluateAutoScaleOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolIdentity : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentity>
    {
        internal BatchPoolIdentity() { }
        public Azure.Compute.Batch.BatchPoolIdentityType Type { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchUserAssignedIdentity> UserAssignedIdentities { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolIdentity System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolIdentity System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolIdentityReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentityReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentityReference>
    {
        public BatchPoolIdentityReference() { }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolIdentityReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolIdentityReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolIdentityReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentityReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolIdentityReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolIdentityReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentityReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentityReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolIdentityReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchPoolIdentityType : System.IEquatable<Azure.Compute.Batch.BatchPoolIdentityType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchPoolIdentityType(string value) { throw null; }
        public static Azure.Compute.Batch.BatchPoolIdentityType None { get { throw null; } }
        public static Azure.Compute.Batch.BatchPoolIdentityType UserAssigned { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchPoolIdentityType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchPoolIdentityType left, Azure.Compute.Batch.BatchPoolIdentityType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolIdentityType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolIdentityType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchPoolIdentityType left, Azure.Compute.Batch.BatchPoolIdentityType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchPoolInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolInfo>
    {
        public BatchPoolInfo() { }
        public Azure.Compute.Batch.BatchAutoPoolSpecification AutoPoolSpecification { get { throw null; } set { } }
        public string PoolId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchPoolLifetimeOption : System.IEquatable<Azure.Compute.Batch.BatchPoolLifetimeOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchPoolLifetimeOption(string value) { throw null; }
        public static Azure.Compute.Batch.BatchPoolLifetimeOption JobOption { get { throw null; } }
        public static Azure.Compute.Batch.BatchPoolLifetimeOption JobScheduleOption { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchPoolLifetimeOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchPoolLifetimeOption left, Azure.Compute.Batch.BatchPoolLifetimeOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolLifetimeOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolLifetimeOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchPoolLifetimeOption left, Azure.Compute.Batch.BatchPoolLifetimeOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchPoolNodeCounts : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolNodeCounts>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolNodeCounts>
    {
        internal BatchPoolNodeCounts() { }
        public Azure.Compute.Batch.BatchNodeCounts Dedicated { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeCounts LowPriority { get { throw null; } }
        public string PoolId { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolNodeCounts JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolNodeCounts PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolNodeCounts System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolNodeCounts>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolNodeCounts>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolNodeCounts System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolNodeCounts>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolNodeCounts>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolNodeCounts>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolReplaceOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolReplaceOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolReplaceOptions>
    {
        public BatchPoolReplaceOptions(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolReplaceOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolReplaceOptions batchPoolReplaceOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolReplaceOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolReplaceOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolReplaceOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolReplaceOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolReplaceOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolReplaceOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolReplaceOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolReplaceOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolResizeOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResizeOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResizeOptions>
    {
        public BatchPoolResizeOptions() { }
        public Azure.Compute.Batch.BatchNodeDeallocationOption? NodeDeallocationOption { get { throw null; } set { } }
        public System.TimeSpan? ResizeTimeout { get { throw null; } set { } }
        public int? TargetDedicatedNodes { get { throw null; } set { } }
        public int? TargetLowPriorityNodes { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolResizeOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolResizeOptions batchPoolResizeOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolResizeOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolResizeOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResizeOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResizeOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolResizeOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResizeOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResizeOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResizeOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolResourceStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResourceStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResourceStatistics>
    {
        internal BatchPoolResourceStatistics() { }
        public float AvgCpuPercentage { get { throw null; } }
        public float AvgDiskGiB { get { throw null; } }
        public float AvgMemoryGiB { get { throw null; } }
        public float DiskReadGiB { get { throw null; } }
        public long DiskReadIops { get { throw null; } }
        public float DiskWriteGiB { get { throw null; } }
        public long DiskWriteIops { get { throw null; } }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public float NetworkReadGiB { get { throw null; } }
        public float NetworkWriteGiB { get { throw null; } }
        public float PeakDiskGiB { get { throw null; } }
        public float PeakMemoryGiB { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolResourceStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolResourceStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolResourceStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResourceStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolResourceStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolResourceStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResourceStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResourceStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolResourceStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolSpecification : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolSpecification>
    {
        public BatchPoolSpecification() { }
        public BatchPoolSpecification(string vmSize) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public System.TimeSpan? AutoScaleEvaluationInterval { get { throw null; } set { } }
        public string AutoScaleFormula { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public bool? EnableAutoScale { get { throw null; } set { } }
        public bool? EnableInterNodeCommunication { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.MountConfiguration> MountConfiguration { get { throw null; } }
        public Azure.Compute.Batch.NetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public System.TimeSpan? ResizeTimeout { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } set { } }
        public int? TargetDedicatedNodes { get { throw null; } set { } }
        public int? TargetLowPriorityNodes { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskSchedulingPolicy TaskSchedulingPolicy { get { throw null; } set { } }
        public int? TaskSlotsPerNode { get { throw null; } set { } }
        public Azure.Compute.Batch.UpgradePolicy UpgradePolicy { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.UserAccount> UserAccounts { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration { get { throw null; } set { } }
        public string VmSize { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolSpecification System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolSpecification System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchPoolState : System.IEquatable<Azure.Compute.Batch.BatchPoolState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchPoolState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchPoolState Active { get { throw null; } }
        public static Azure.Compute.Batch.BatchPoolState Deleting { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchPoolState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchPoolState left, Azure.Compute.Batch.BatchPoolState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchPoolState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchPoolState left, Azure.Compute.Batch.BatchPoolState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchPoolStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolStatistics>
    {
        internal BatchPoolStatistics() { }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolResourceStatistics ResourceStatistics { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public Azure.Compute.Batch.BatchPoolUsageStatistics UsageStatistics { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolUpdateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUpdateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUpdateOptions>
    {
        public BatchPoolUpdateOptions() { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public string DisplayName { get { throw null; } set { } }
        public bool? EnableInterNodeCommunication { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchMetadataItem> Metadata { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.MountConfiguration> MountConfiguration { get { throw null; } }
        public Azure.Compute.Batch.NetworkConfiguration NetworkConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchStartTask StartTask { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskSchedulingPolicy TaskSchedulingPolicy { get { throw null; } set { } }
        public int? TaskSlotsPerNode { get { throw null; } set { } }
        public Azure.Compute.Batch.UpgradePolicy UpgradePolicy { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.UserAccount> UserAccounts { get { throw null; } }
        public Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration { get { throw null; } set { } }
        public string VmSize { get { throw null; } set { } }
        public Azure.Compute.Batch.VirtualMachineSkuProfile VmSkuProfile { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchPoolUpdateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchPoolUpdateOptions batchPoolUpdateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchPoolUpdateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolUpdateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUpdateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUpdateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolUpdateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUpdateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUpdateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUpdateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolUsageMetrics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageMetrics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageMetrics>
    {
        internal BatchPoolUsageMetrics() { }
        public System.DateTimeOffset EndTime { get { throw null; } }
        public string PoolId { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public float TotalCoreHours { get { throw null; } }
        public string VmSize { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolUsageMetrics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolUsageMetrics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolUsageMetrics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageMetrics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageMetrics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolUsageMetrics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageMetrics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageMetrics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageMetrics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPoolUsageStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageStatistics>
    {
        internal BatchPoolUsageStatistics() { }
        public System.TimeSpan DedicatedCoreTime { get { throw null; } }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPoolUsageStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPoolUsageStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPoolUsageStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPoolUsageStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPoolUsageStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPoolUsageStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchPublicIpAddressConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>
    {
        public BatchPublicIpAddressConfiguration() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> IpAddressIds { get { throw null; } }
        public Azure.Compute.Batch.IpAddressProvisioningType? IpAddressProvisioningType { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.IPFamily> IpFamilies { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.IPTag> IpTags { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchPublicIpAddressConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchPublicIpAddressConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchPublicIpAddressConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchPublicIpAddressConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchPublicIpAddressConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchStartTask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTask>
    {
        public BatchStartTask() { }
        public BatchStartTask(string commandLine) { }
        public string CommandLine { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public int? MaxTaskRetryCount { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } set { } }
        public bool? WaitForSuccess { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchStartTask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchStartTask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchStartTask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchStartTask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchStartTaskInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTaskInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTaskInfo>
    {
        internal BatchStartTaskInfo() { }
        public Azure.Compute.Batch.BatchTaskContainerExecutionInfo ContainerInfo { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureInfo FailureInfo { get { throw null; } }
        public System.DateTimeOffset? LastRetryTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionResult? Result { get { throw null; } }
        public int RetryCount { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public Azure.Compute.Batch.BatchStartTaskState State { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchStartTaskInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchStartTaskInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchStartTaskInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTaskInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchStartTaskInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchStartTaskInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTaskInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTaskInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchStartTaskInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchStartTaskState : System.IEquatable<Azure.Compute.Batch.BatchStartTaskState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchStartTaskState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchStartTaskState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchStartTaskState Running { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchStartTaskState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchStartTaskState left, Azure.Compute.Batch.BatchStartTaskState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchStartTaskState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchStartTaskState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchStartTaskState left, Azure.Compute.Batch.BatchStartTaskState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchSubtask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSubtask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSubtask>
    {
        internal BatchSubtask() { }
        public Azure.Compute.Batch.BatchTaskContainerExecutionInfo ContainerInfo { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureInfo FailureInfo { get { throw null; } }
        public int? Id { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeInfo NodeInfo { get { throw null; } }
        public Azure.Compute.Batch.BatchSubtaskState? PreviousState { get { throw null; } }
        public System.DateTimeOffset? PreviousStateTransitionTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionResult? Result { get { throw null; } }
        public System.DateTimeOffset? StartTime { get { throw null; } }
        public Azure.Compute.Batch.BatchSubtaskState? State { get { throw null; } }
        public System.DateTimeOffset? StateTransitionTime { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchSubtask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchSubtask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchSubtask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSubtask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSubtask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchSubtask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSubtask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSubtask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSubtask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchSubtaskState : System.IEquatable<Azure.Compute.Batch.BatchSubtaskState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchSubtaskState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchSubtaskState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchSubtaskState Preparing { get { throw null; } }
        public static Azure.Compute.Batch.BatchSubtaskState Running { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchSubtaskState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchSubtaskState left, Azure.Compute.Batch.BatchSubtaskState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchSubtaskState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchSubtaskState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchSubtaskState left, Azure.Compute.Batch.BatchSubtaskState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchSupportedImage : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSupportedImage>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSupportedImage>
    {
        internal BatchSupportedImage() { }
        public System.DateTimeOffset? BatchSupportEndOfLife { get { throw null; } }
        public System.Collections.Generic.IList<string> Capabilities { get { throw null; } }
        public Azure.Compute.Batch.BatchVmImageReference ImageReference { get { throw null; } }
        public string NodeAgentSkuId { get { throw null; } }
        public Azure.Compute.Batch.OSType OsType { get { throw null; } }
        public Azure.Compute.Batch.ImageVerificationType VerificationType { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchSupportedImage JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchSupportedImage PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchSupportedImage System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSupportedImage>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchSupportedImage>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchSupportedImage System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSupportedImage>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSupportedImage>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchSupportedImage>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTask : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTask>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTask>
    {
        public BatchTask() { }
        public Azure.Compute.Batch.BatchAffinityInfo AffinityInfo { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public string CommandLine { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskConstraints Constraints { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } }
        public System.DateTimeOffset CreationTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskDependencies DependsOn { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public Azure.ETag ETag { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionInfo ExecutionInfo { get { throw null; } }
        public Azure.Compute.Batch.ExitConditions ExitConditions { get { throw null; } }
        public string Id { get { throw null; } }
        public System.DateTimeOffset LastModified { get { throw null; } }
        public Azure.Compute.Batch.MultiInstanceSettings MultiInstanceSettings { get { throw null; } }
        public Azure.Compute.Batch.BatchNodeInfo NodeInfo { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.OutputFile> OutputFiles { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskState? PreviousState { get { throw null; } }
        public System.DateTimeOffset? PreviousStateTransitionTime { get { throw null; } }
        public int? RequiredSlots { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskState State { get { throw null; } }
        public System.DateTimeOffset StateTransitionTime { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskStatistics TaskStatistics { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTask JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchTask (Azure.Response response) { throw null; }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchTask batchTask) { throw null; }
        protected virtual Azure.Compute.Batch.BatchTask PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTask System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTask>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTask>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTask System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTask>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTask>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTask>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchTaskAddStatus : System.IEquatable<Azure.Compute.Batch.BatchTaskAddStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchTaskAddStatus(string value) { throw null; }
        public static Azure.Compute.Batch.BatchTaskAddStatus ClientError { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskAddStatus ServerError { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskAddStatus Success { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchTaskAddStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchTaskAddStatus left, Azure.Compute.Batch.BatchTaskAddStatus right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskAddStatus (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskAddStatus? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchTaskAddStatus left, Azure.Compute.Batch.BatchTaskAddStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchTaskConstraints : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskConstraints>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskConstraints>
    {
        public BatchTaskConstraints() { }
        public int? MaxTaskRetryCount { get { throw null; } set { } }
        public System.TimeSpan? MaxWallClockTime { get { throw null; } set { } }
        public System.TimeSpan? RetentionTime { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchTaskConstraints JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskConstraints PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskConstraints System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskConstraints>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskConstraints>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskConstraints System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskConstraints>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskConstraints>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskConstraints>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskContainerExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>
    {
        internal BatchTaskContainerExecutionInfo() { }
        public string ContainerId { get { throw null; } }
        public string Error { get { throw null; } }
        public string State { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskContainerExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskContainerExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskContainerExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskContainerExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskContainerSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerSettings>
    {
        public BatchTaskContainerSettings() { }
        public BatchTaskContainerSettings(string imageName) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ContainerHostBatchBindMountEntry> ContainerHostBatchBindMounts { get { throw null; } }
        public string ContainerRunOptions { get { throw null; } set { } }
        public string ImageName { get { throw null; } set { } }
        public Azure.Compute.Batch.ContainerRegistryReference Registry { get { throw null; } set { } }
        public Azure.Compute.Batch.ContainerWorkingDirectory? WorkingDirectory { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchTaskContainerSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskContainerSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskContainerSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskContainerSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskContainerSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskContainerSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskCounts : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCounts>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCounts>
    {
        internal BatchTaskCounts() { }
        public int Active { get { throw null; } }
        public int Completed { get { throw null; } }
        public int Failed { get { throw null; } }
        public int Running { get { throw null; } }
        public int Succeeded { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskCounts JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskCounts PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskCounts System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCounts>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCounts>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskCounts System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCounts>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCounts>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCounts>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskCountsResult : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCountsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCountsResult>
    {
        internal BatchTaskCountsResult() { }
        public Azure.Compute.Batch.BatchTaskCounts TaskCounts { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskSlotCounts TaskSlotCounts { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskCountsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.BatchTaskCountsResult (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.BatchTaskCountsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskCountsResult System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCountsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCountsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskCountsResult System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCountsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCountsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCountsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskCreateOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateOptions>
    {
        public BatchTaskCreateOptions(string id, string commandLine) { }
        public Azure.Compute.Batch.BatchAffinityInfo AffinityInfo { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchApplicationPackageReference> ApplicationPackageReferences { get { throw null; } }
        public string CommandLine { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskConstraints Constraints { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskContainerSettings ContainerSettings { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchTaskDependencies DependsOn { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.EnvironmentSetting> EnvironmentSettings { get { throw null; } }
        public Azure.Compute.Batch.ExitConditions ExitConditions { get { throw null; } set { } }
        public string Id { get { throw null; } }
        public Azure.Compute.Batch.MultiInstanceSettings MultiInstanceSettings { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.OutputFile> OutputFiles { get { throw null; } }
        public int? RequiredSlots { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> ResourceFiles { get { throw null; } }
        public Azure.Compute.Batch.UserIdentity UserIdentity { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchTaskCreateOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchTaskCreateOptions batchTaskCreateOptions) { throw null; }
        protected virtual Azure.Compute.Batch.BatchTaskCreateOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskCreateOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskCreateOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskCreateResult : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateResult>
    {
        internal BatchTaskCreateResult() { }
        public Azure.Compute.Batch.BatchError Error { get { throw null; } }
        public Azure.ETag? ETag { get { throw null; } }
        public System.DateTimeOffset? LastModified { get { throw null; } }
        public string Location { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskAddStatus Status { get { throw null; } }
        public string TaskId { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskCreateResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskCreateResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskCreateResult System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskCreateResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskCreateResult System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskCreateResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskDependencies : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskDependencies>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskDependencies>
    {
        public BatchTaskDependencies() { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchTaskIdRange> TaskIdRanges { get { throw null; } }
        public System.Collections.Generic.IList<string> TaskIds { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskDependencies JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskDependencies PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskDependencies System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskDependencies>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskDependencies>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskDependencies System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskDependencies>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskDependencies>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskDependencies>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskExecutionInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskExecutionInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskExecutionInfo>
    {
        internal BatchTaskExecutionInfo() { }
        public Azure.Compute.Batch.BatchTaskContainerExecutionInfo ContainerInfo { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskFailureInfo FailureInfo { get { throw null; } }
        public System.DateTimeOffset? LastRequeueTime { get { throw null; } }
        public System.DateTimeOffset? LastRetryTime { get { throw null; } }
        public int RequeueCount { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskExecutionResult? Result { get { throw null; } }
        public int RetryCount { get { throw null; } }
        public System.DateTimeOffset? StartTime { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskExecutionInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskExecutionInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskExecutionInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskExecutionInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskExecutionInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskExecutionInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskExecutionInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskExecutionInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskExecutionInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchTaskExecutionResult : System.IEquatable<Azure.Compute.Batch.BatchTaskExecutionResult>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchTaskExecutionResult(string value) { throw null; }
        public static Azure.Compute.Batch.BatchTaskExecutionResult Failure { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskExecutionResult Success { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchTaskExecutionResult other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchTaskExecutionResult left, Azure.Compute.Batch.BatchTaskExecutionResult right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskExecutionResult (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskExecutionResult? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchTaskExecutionResult left, Azure.Compute.Batch.BatchTaskExecutionResult right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchTaskFailureInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskFailureInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskFailureInfo>
    {
        internal BatchTaskFailureInfo() { }
        public Azure.Compute.Batch.BatchErrorSourceCategory Category { get { throw null; } }
        public string Code { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchNameValuePair> Details { get { throw null; } }
        public string Message { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskFailureInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskFailureInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskFailureInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskFailureInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskFailureInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskFailureInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskFailureInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskFailureInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskFailureInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchTaskFailureMode : System.IEquatable<Azure.Compute.Batch.BatchTaskFailureMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchTaskFailureMode(string value) { throw null; }
        public static Azure.Compute.Batch.BatchTaskFailureMode NoAction { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskFailureMode PerformExitOptionsJobAction { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchTaskFailureMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchTaskFailureMode left, Azure.Compute.Batch.BatchTaskFailureMode right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskFailureMode (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskFailureMode? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchTaskFailureMode left, Azure.Compute.Batch.BatchTaskFailureMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchTaskGroup : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskGroup>
    {
        public BatchTaskGroup(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskCreateOptions> tasks) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchTaskCreateOptions> Tasks { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskGroup JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.BatchTaskGroup batchTaskGroup) { throw null; }
        protected virtual Azure.Compute.Batch.BatchTaskGroup PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskGroup System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskGroup System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskIdRange : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskIdRange>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskIdRange>
    {
        public BatchTaskIdRange(int start, int end) { }
        public int End { get { throw null; } set { } }
        public int Start { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchTaskIdRange JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskIdRange PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskIdRange System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskIdRange>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskIdRange>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskIdRange System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskIdRange>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskIdRange>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskIdRange>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskInfo>
    {
        internal BatchTaskInfo() { }
        public Azure.Compute.Batch.BatchTaskExecutionInfo ExecutionInfo { get { throw null; } }
        public string JobId { get { throw null; } }
        public int? SubtaskId { get { throw null; } }
        public string TaskId { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskState TaskState { get { throw null; } }
        public System.Uri TaskUri { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskSchedulingPolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>
    {
        public BatchTaskSchedulingPolicy() { }
        public BatchTaskSchedulingPolicy(Azure.Compute.Batch.BatchNodeFillType nodeFillType) { }
        public Azure.Compute.Batch.BatchJobDefaultOrder? JobDefaultOrder { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodeFillType NodeFillType { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchTaskSchedulingPolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskSchedulingPolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskSchedulingPolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskSchedulingPolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSchedulingPolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchTaskSlotCounts : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSlotCounts>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSlotCounts>
    {
        internal BatchTaskSlotCounts() { }
        public int Active { get { throw null; } }
        public int Completed { get { throw null; } }
        public int Failed { get { throw null; } }
        public int Running { get { throw null; } }
        public int Succeeded { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskSlotCounts JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskSlotCounts PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskSlotCounts System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSlotCounts>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskSlotCounts>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskSlotCounts System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSlotCounts>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSlotCounts>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskSlotCounts>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct BatchTaskState : System.IEquatable<Azure.Compute.Batch.BatchTaskState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public BatchTaskState(string value) { throw null; }
        public static Azure.Compute.Batch.BatchTaskState Active { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskState Completed { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskState Preparing { get { throw null; } }
        public static Azure.Compute.Batch.BatchTaskState Running { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.BatchTaskState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.BatchTaskState left, Azure.Compute.Batch.BatchTaskState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.BatchTaskState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.BatchTaskState left, Azure.Compute.Batch.BatchTaskState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BatchTaskStatistics : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskStatistics>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskStatistics>
    {
        internal BatchTaskStatistics() { }
        public System.TimeSpan KernelCpuTime { get { throw null; } }
        public System.DateTimeOffset LastUpdateTime { get { throw null; } }
        public float ReadIoGiB { get { throw null; } }
        public long ReadIops { get { throw null; } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public System.TimeSpan UserCpuTime { get { throw null; } }
        public System.TimeSpan WaitTime { get { throw null; } }
        public System.TimeSpan WallClockTime { get { throw null; } }
        public float WriteIoGiB { get { throw null; } }
        public long WriteIops { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchTaskStatistics JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchTaskStatistics PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchTaskStatistics System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskStatistics>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchTaskStatistics>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchTaskStatistics System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskStatistics>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskStatistics>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchTaskStatistics>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchUefiSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUefiSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUefiSettings>
    {
        public BatchUefiSettings() { }
        public bool? SecureBootEnabled { get { throw null; } set { } }
        public bool? VTpmEnabled { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchUefiSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchUefiSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchUefiSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUefiSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUefiSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchUefiSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUefiSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUefiSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUefiSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchUserAssignedIdentity : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUserAssignedIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUserAssignedIdentity>
    {
        internal BatchUserAssignedIdentity() { }
        public string ClientId { get { throw null; } }
        public string PrincipalId { get { throw null; } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        protected virtual Azure.Compute.Batch.BatchUserAssignedIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchUserAssignedIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchUserAssignedIdentity System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUserAssignedIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchUserAssignedIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchUserAssignedIdentity System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUserAssignedIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUserAssignedIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchUserAssignedIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchVmDiskSecurityProfile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>
    {
        public BatchVmDiskSecurityProfile() { }
        public Azure.Compute.Batch.SecurityEncryptionTypes? SecurityEncryptionType { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchVmDiskSecurityProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchVmDiskSecurityProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchVmDiskSecurityProfile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchVmDiskSecurityProfile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmDiskSecurityProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class BatchVmImageReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmImageReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmImageReference>
    {
        public BatchVmImageReference() { }
        public string CommunityGalleryImageId { get { throw null; } set { } }
        public string ExactVersion { get { throw null; } }
        public string Offer { get { throw null; } set { } }
        public string Publisher { get { throw null; } set { } }
        public string SharedGalleryImageId { get { throw null; } set { } }
        public string Sku { get { throw null; } set { } }
        public string Version { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier VirtualMachineImageId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.BatchVmImageReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.BatchVmImageReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.BatchVmImageReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmImageReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.BatchVmImageReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.BatchVmImageReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmImageReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmImageReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.BatchVmImageReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CachingType : System.IEquatable<Azure.Compute.Batch.CachingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CachingType(string value) { throw null; }
        public static Azure.Compute.Batch.CachingType None { get { throw null; } }
        public static Azure.Compute.Batch.CachingType ReadOnly { get { throw null; } }
        public static Azure.Compute.Batch.CachingType ReadWrite { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.CachingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.CachingType left, Azure.Compute.Batch.CachingType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.CachingType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.CachingType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.CachingType left, Azure.Compute.Batch.CachingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CifsMountConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.CifsMountConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.CifsMountConfiguration>
    {
        public CifsMountConfiguration(string username, string source, string relativeMountPath, string password) { }
        public string MountOptions { get { throw null; } set { } }
        public string Password { get { throw null; } set { } }
        public string RelativeMountPath { get { throw null; } set { } }
        public string Source { get { throw null; } set { } }
        public string Username { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.CifsMountConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.CifsMountConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.CifsMountConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.CifsMountConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.CifsMountConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.CifsMountConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.CifsMountConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.CifsMountConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.CifsMountConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ComputeBatchModelFactory
    {
        public static Azure.Compute.Batch.AutomaticOsUpgradePolicy AutomaticOsUpgradePolicy(bool? disableAutomaticRollback = default(bool?), bool? enableAutomaticOsUpgrade = default(bool?), bool? useRollingUpgradePolicy = default(bool?), bool? osRollingUpgradeDeferral = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.AutoScaleRun AutoScaleRun(System.DateTimeOffset timestamp = default(System.DateTimeOffset), string results = null, Azure.Compute.Batch.AutoScaleRunError error = null) { throw null; }
        public static Azure.Compute.Batch.AutoScaleRunError AutoScaleRunError(string code = null, string message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNameValuePair> values = null) { throw null; }
        public static Azure.Compute.Batch.AutoUserSpecification AutoUserSpecification(Azure.Compute.Batch.AutoUserScope? scope = default(Azure.Compute.Batch.AutoUserScope?), Azure.Compute.Batch.ElevationLevel? elevationLevel = default(Azure.Compute.Batch.ElevationLevel?)) { throw null; }
        public static Azure.Compute.Batch.AzureBlobFileSystemConfiguration AzureBlobFileSystemConfiguration(string accountName = null, string containerName = null, string accountKey = null, string sasKey = null, string blobfuseOptions = null, string relativeMountPath = null, Azure.Compute.Batch.BatchNodeIdentityReference identityReference = null) { throw null; }
        public static Azure.Compute.Batch.AzureFileShareConfiguration AzureFileShareConfiguration(string accountName = null, string accountKey = null, System.Uri azureFileUri = null, string relativeMountPath = null, string mountOptions = null) { throw null; }
        public static Azure.Compute.Batch.BatchAffinityInfo BatchAffinityInfo(string affinityId = null) { throw null; }
        public static Azure.Compute.Batch.BatchApplication BatchApplication(string id = null, string displayName = null, System.Collections.Generic.IEnumerable<string> versions = null) { throw null; }
        public static Azure.Compute.Batch.BatchApplicationPackageReference BatchApplicationPackageReference(string applicationId = null, string version = null) { throw null; }
        public static Azure.Compute.Batch.BatchAutoPoolSpecification BatchAutoPoolSpecification(string autoPoolIdPrefix = null, Azure.Compute.Batch.BatchPoolLifetimeOption poolLifetimeOption = default(Azure.Compute.Batch.BatchPoolLifetimeOption), bool? keepAlive = default(bool?), Azure.Compute.Batch.BatchPoolSpecification pool = null) { throw null; }
        public static Azure.Compute.Batch.BatchContainerConfiguration BatchContainerConfiguration(Azure.Compute.Batch.ContainerType type = default(Azure.Compute.Batch.ContainerType), System.Collections.Generic.IEnumerable<string> containerImageNames = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ContainerRegistryReference> containerRegistries = null) { throw null; }
        public static Azure.Compute.Batch.BatchCreateTaskCollectionResult BatchCreateTaskCollectionResult(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskCreateResult> results = null) { throw null; }
        public static Azure.Compute.Batch.BatchDiffDiskSettings BatchDiffDiskSettings(Azure.Compute.Batch.DiffDiskPlacement? placement = default(Azure.Compute.Batch.DiffDiskPlacement?)) { throw null; }
        public static Azure.Compute.Batch.BatchError BatchError(string code = null, Azure.Compute.Batch.BatchErrorMessage message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchErrorDetail> values = null) { throw null; }
        public static Azure.Compute.Batch.BatchErrorDetail BatchErrorDetail(string key = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.BatchErrorMessage BatchErrorMessage(string lang = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.BatchFileProperties BatchFileProperties(bool isDirectory = false, string mode = null, System.Uri fileUri = null, System.DateTime creationTime = default(System.DateTime)) { throw null; }
        public static Azure.Compute.Batch.BatchInboundNatPool BatchInboundNatPool(string name = null, Azure.Compute.Batch.InboundEndpointProtocol protocol = default(Azure.Compute.Batch.InboundEndpointProtocol), int backendPort = 0, int frontendPortRangeStart = 0, int frontendPortRangeEnd = 0, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.NetworkSecurityGroupRule> networkSecurityGroupRules = null) { throw null; }
        public static Azure.Compute.Batch.BatchJob BatchJob(string id = null, string displayName = null, bool? usesTaskDependencies = default(bool?), System.Uri uri = null, Azure.ETag eTag = default(Azure.ETag), System.DateTimeOffset lastModified = default(System.DateTimeOffset), System.DateTimeOffset creationTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchJobState state = default(Azure.Compute.Batch.BatchJobState), System.DateTimeOffset stateTransitionTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchJobState? previousState = default(Azure.Compute.Batch.BatchJobState?), System.DateTimeOffset? previousStateTransitionTime = default(System.DateTimeOffset?), int? priority = default(int?), bool? allowTaskPreemption = default(bool?), int? maxParallelTasks = default(int?), Azure.Compute.Batch.BatchJobConstraints constraints = null, Azure.Compute.Batch.BatchJobManagerTask jobManagerTask = null, Azure.Compute.Batch.BatchJobPreparationTask jobPreparationTask = null, Azure.Compute.Batch.BatchJobReleaseTask jobReleaseTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> commonEnvironmentSettings = null, Azure.Compute.Batch.BatchPoolInfo poolInfo = null, Azure.Compute.Batch.BatchAllTasksCompleteMode? allTasksCompleteMode = default(Azure.Compute.Batch.BatchAllTasksCompleteMode?), Azure.Compute.Batch.BatchTaskFailureMode? taskFailureMode = default(Azure.Compute.Batch.BatchTaskFailureMode?), Azure.Compute.Batch.BatchJobNetworkConfiguration networkConfiguration = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, Azure.Compute.Batch.BatchJobExecutionInfo executionInfo = null, Azure.Compute.Batch.BatchJobStatistics jobStatistics = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobConstraints BatchJobConstraints(System.TimeSpan? maxWallClockTime = default(System.TimeSpan?), int? maxTaskRetryCount = default(int?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobCreateOptions BatchJobCreateOptions(string id = null, string displayName = null, bool? usesTaskDependencies = default(bool?), int? priority = default(int?), bool? allowTaskPreemption = default(bool?), int? maxParallelTasks = default(int?), Azure.Compute.Batch.BatchJobConstraints constraints = null, Azure.Compute.Batch.BatchJobManagerTask jobManagerTask = null, Azure.Compute.Batch.BatchJobPreparationTask jobPreparationTask = null, Azure.Compute.Batch.BatchJobReleaseTask jobReleaseTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> commonEnvironmentSettings = null, Azure.Compute.Batch.BatchPoolInfo poolInfo = null, Azure.Compute.Batch.BatchAllTasksCompleteMode? allTasksCompleteMode = default(Azure.Compute.Batch.BatchAllTasksCompleteMode?), Azure.Compute.Batch.BatchTaskFailureMode? taskFailureMode = default(Azure.Compute.Batch.BatchTaskFailureMode?), Azure.Compute.Batch.BatchJobNetworkConfiguration networkConfiguration = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobDisableOptions BatchJobDisableOptions(Azure.Compute.Batch.DisableBatchJobOption jobOption = default(Azure.Compute.Batch.DisableBatchJobOption)) { throw null; }
        public static Azure.Compute.Batch.BatchJobExecutionInfo BatchJobExecutionInfo(System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), string poolId = null, Azure.Compute.Batch.BatchJobSchedulingError schedulingError = null, string terminationReason = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobManagerTask BatchJobManagerTask(string id = null, string displayName = null, string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.OutputFile> outputFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, Azure.Compute.Batch.BatchTaskConstraints constraints = null, int? requiredSlots = default(int?), bool? killJobOnCompletion = default(bool?), Azure.Compute.Batch.UserIdentity userIdentity = null, bool? runExclusive = default(bool?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, bool? allowLowPriorityNode = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobNetworkConfiguration BatchJobNetworkConfiguration(string subnetId = null, bool? skipWithdrawFromVnet = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobPreparationAndReleaseTaskStatus BatchJobPreparationAndReleaseTaskStatus(string poolId = null, string nodeId = null, System.Uri nodeUri = null, Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo jobPreparationTaskExecutionInfo = null, Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo jobReleaseTaskExecutionInfo = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobPreparationTask BatchJobPreparationTask(string id = null, string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, Azure.Compute.Batch.BatchTaskConstraints constraints = null, bool? waitForSuccess = default(bool?), Azure.Compute.Batch.UserIdentity userIdentity = null, bool? rerunOnNodeRebootAfterSuccess = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobPreparationTaskExecutionInfo BatchJobPreparationTaskExecutionInfo(System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchJobPreparationTaskState state = default(Azure.Compute.Batch.BatchJobPreparationTaskState), string taskRootDirectory = null, System.Uri taskRootDirectoryUri = null, int? exitCode = default(int?), Azure.Compute.Batch.BatchTaskContainerExecutionInfo containerInfo = null, Azure.Compute.Batch.BatchTaskFailureInfo failureInfo = null, int retryCount = 0, System.DateTimeOffset? lastRetryTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchTaskExecutionResult? result = default(Azure.Compute.Batch.BatchTaskExecutionResult?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobReleaseTask BatchJobReleaseTask(string id = null, string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, System.TimeSpan? maxWallClockTime = default(System.TimeSpan?), System.TimeSpan? retentionTime = default(System.TimeSpan?), Azure.Compute.Batch.UserIdentity userIdentity = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobReleaseTaskExecutionInfo BatchJobReleaseTaskExecutionInfo(System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchJobReleaseTaskState state = default(Azure.Compute.Batch.BatchJobReleaseTaskState), string taskRootDirectory = null, System.Uri taskRootDirectoryUri = null, int? exitCode = default(int?), Azure.Compute.Batch.BatchTaskContainerExecutionInfo containerInfo = null, Azure.Compute.Batch.BatchTaskFailureInfo failureInfo = null, Azure.Compute.Batch.BatchTaskExecutionResult? result = default(Azure.Compute.Batch.BatchTaskExecutionResult?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobSchedule BatchJobSchedule(string id = null, string displayName = null, System.Uri uri = null, Azure.ETag eTag = default(Azure.ETag), System.DateTimeOffset lastModified = default(System.DateTimeOffset), System.DateTimeOffset creationTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchJobScheduleState state = default(Azure.Compute.Batch.BatchJobScheduleState), System.DateTimeOffset stateTransitionTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchJobScheduleState? previousState = default(Azure.Compute.Batch.BatchJobScheduleState?), System.DateTimeOffset? previousStateTransitionTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchJobScheduleConfiguration schedule = null, Azure.Compute.Batch.BatchJobSpecification jobSpecification = null, Azure.Compute.Batch.BatchJobScheduleExecutionInfo executionInfo = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, Azure.Compute.Batch.BatchJobScheduleStatistics jobScheduleStatistics = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleConfiguration BatchJobScheduleConfiguration(System.DateTimeOffset? doNotRunBefore = default(System.DateTimeOffset?), System.DateTimeOffset? doNotRunAfter = default(System.DateTimeOffset?), System.TimeSpan? startWindow = default(System.TimeSpan?), System.TimeSpan? recurrenceInterval = default(System.TimeSpan?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleCreateOptions BatchJobScheduleCreateOptions(string id = null, string displayName = null, Azure.Compute.Batch.BatchJobScheduleConfiguration schedule = null, Azure.Compute.Batch.BatchJobSpecification jobSpecification = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleExecutionInfo BatchJobScheduleExecutionInfo(System.DateTimeOffset? nextRunTime = default(System.DateTimeOffset?), Azure.Compute.Batch.RecentBatchJob recentJob = null, System.DateTimeOffset? endTime = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleStatistics BatchJobScheduleStatistics(System.Uri uri = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), System.TimeSpan userCpuTime = default(System.TimeSpan), System.TimeSpan kernelCpuTime = default(System.TimeSpan), System.TimeSpan duration = default(System.TimeSpan), long readIops = (long)0, long writeIops = (long)0, float readIoGiB = 0f, float writeIoGiB = 0f, long succeededTasksCount = (long)0, long failedTasksCount = (long)0, long taskRetriesCount = (long)0, System.TimeSpan waitTime = default(System.TimeSpan)) { throw null; }
        public static Azure.Compute.Batch.BatchJobScheduleUpdateOptions BatchJobScheduleUpdateOptions(Azure.Compute.Batch.BatchJobScheduleConfiguration schedule = null, Azure.Compute.Batch.BatchJobSpecification jobSpecification = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobSchedulingError BatchJobSchedulingError(Azure.Compute.Batch.BatchErrorSourceCategory category = default(Azure.Compute.Batch.BatchErrorSourceCategory), string code = null, string message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNameValuePair> details = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobSpecification BatchJobSpecification(int? priority = default(int?), bool? allowTaskPreemption = default(bool?), int? maxParallelTasks = default(int?), string displayName = null, bool? usesTaskDependencies = default(bool?), Azure.Compute.Batch.BatchAllTasksCompleteMode? allTasksCompleteMode = default(Azure.Compute.Batch.BatchAllTasksCompleteMode?), Azure.Compute.Batch.BatchTaskFailureMode? taskFailureMode = default(Azure.Compute.Batch.BatchTaskFailureMode?), Azure.Compute.Batch.BatchJobNetworkConfiguration networkConfiguration = null, Azure.Compute.Batch.BatchJobConstraints constraints = null, Azure.Compute.Batch.BatchJobManagerTask jobManagerTask = null, Azure.Compute.Batch.BatchJobPreparationTask jobPreparationTask = null, Azure.Compute.Batch.BatchJobReleaseTask jobReleaseTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> commonEnvironmentSettings = null, Azure.Compute.Batch.BatchPoolInfo poolInfo = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobStatistics BatchJobStatistics(System.Uri uri = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), System.TimeSpan userCpuTime = default(System.TimeSpan), System.TimeSpan kernelCpuTime = default(System.TimeSpan), System.TimeSpan wallClockTime = default(System.TimeSpan), long readIops = (long)0, long writeIops = (long)0, float readIoGiB = 0f, float writeIoGiB = 0f, long succeededTasksCount = (long)0, long failedTasksCount = (long)0, long taskRetriesCount = (long)0, System.TimeSpan waitTime = default(System.TimeSpan)) { throw null; }
        public static Azure.Compute.Batch.BatchJobTerminateOptions BatchJobTerminateOptions(string terminationReason = null) { throw null; }
        public static Azure.Compute.Batch.BatchJobUpdateOptions BatchJobUpdateOptions(int? priority = default(int?), bool? allowTaskPreemption = default(bool?), int? maxParallelTasks = default(int?), Azure.Compute.Batch.BatchJobConstraints constraints = null, Azure.Compute.Batch.BatchPoolInfo poolInfo = null, Azure.Compute.Batch.BatchAllTasksCompleteMode? allTasksCompleteMode = default(Azure.Compute.Batch.BatchAllTasksCompleteMode?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, Azure.Compute.Batch.BatchJobNetworkConfiguration networkConfiguration = null) { throw null; }
        public static Azure.Compute.Batch.BatchMetadataItem BatchMetadataItem(string name = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.BatchNameValuePair BatchNameValuePair(string name = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.BatchNode BatchNode(string id, System.Uri uri, Azure.Compute.Batch.BatchNodeState state, Azure.Compute.Batch.SchedulingState? schedulingState, System.DateTimeOffset stateTransitionTime, System.DateTimeOffset lastBootTime, System.DateTimeOffset allocationTime, System.Net.IPAddress ipAddress, System.Net.IPAddress ipv6Address, string affinityId, string vmSize, int totalTasksRun, int? runningTasksCount, int? runningTaskSlotsCount, int? totalTasksSucceeded, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskInfo> recentTasks, Azure.Compute.Batch.BatchStartTask startTask, Azure.Compute.Batch.BatchStartTaskInfo startTaskInfo, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNodeError> errors, bool? isDedicated, Azure.Compute.Batch.BatchNodeEndpointConfiguration endpointConfiguration, Azure.Compute.Batch.BatchNodeAgentInfo nodeAgentInfo, Azure.Compute.Batch.VirtualMachineInfo virtualMachineInfo) { throw null; }
        public static Azure.Compute.Batch.BatchNode BatchNode(string id = null, System.Uri uri = null, Azure.Compute.Batch.BatchNodeState state = default(Azure.Compute.Batch.BatchNodeState), Azure.Compute.Batch.SchedulingState? schedulingState = default(Azure.Compute.Batch.SchedulingState?), System.DateTimeOffset stateTransitionTime = default(System.DateTimeOffset), System.DateTimeOffset lastBootTime = default(System.DateTimeOffset), System.DateTimeOffset allocationTime = default(System.DateTimeOffset), System.Net.IPAddress ipAddress = null, System.Net.IPAddress ipv6Address = null, string affinityId = null, string vmSize = null, int totalTasksRun = 0, int? runningTasksCount = default(int?), int? runningTaskSlotsCount = default(int?), int? totalTasksSucceeded = default(int?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskInfo> recentTasks = null, Azure.Compute.Batch.BatchStartTask startTask = null, Azure.Compute.Batch.BatchStartTaskInfo startTaskInfo = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNodeError> errors = null, bool? isDedicated = default(bool?), Azure.Compute.Batch.BatchNodeEndpointConfiguration endpointConfiguration = null, Azure.Compute.Batch.BatchNodeAgentInfo nodeAgentInfo = null, Azure.Compute.Batch.VirtualMachineInfo virtualMachineInfo = null, System.Net.IPAddress publicIPAddress = null, System.Net.IPAddress publicIPv6Address = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeAgentInfo BatchNodeAgentInfo(string version = null, System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeCounts BatchNodeCounts(int creating = 0, int idle = 0, int offline = 0, int preempted = 0, int rebooting = 0, int reimaging = 0, int running = 0, int starting = 0, int startTaskFailed = 0, int leavingPool = 0, int unknown = 0, int unusable = 0, int waitingForStartTask = 0, int deallocated = 0, int deallocating = 0, int total = 0, int upgradingOS = 0) { throw null; }
        public static Azure.Compute.Batch.BatchNodeDeallocateOptions BatchNodeDeallocateOptions(Azure.Compute.Batch.BatchNodeDeallocateOption? nodeDeallocateOption = default(Azure.Compute.Batch.BatchNodeDeallocateOption?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeDisableSchedulingOptions BatchNodeDisableSchedulingOptions(Azure.Compute.Batch.BatchNodeDisableSchedulingOption? nodeDisableSchedulingOption = default(Azure.Compute.Batch.BatchNodeDisableSchedulingOption?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeEndpointConfiguration BatchNodeEndpointConfiguration(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.InboundEndpoint> inboundEndpoints = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeError BatchNodeError(string code = null, string message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNameValuePair> errorDetails = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeFile BatchNodeFile(string name = null, System.Uri uri = null, bool? isDirectory = default(bool?), Azure.Compute.Batch.FileProperties properties = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeIdentityReference BatchNodeIdentityReference(Azure.Core.ResourceIdentifier resourceId = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeInfo BatchNodeInfo(string affinityId = null, System.Uri nodeUri = null, string poolId = null, string nodeId = null, string taskRootDirectory = null, System.Uri taskRootDirectoryUri = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodePlacementConfiguration BatchNodePlacementConfiguration(Azure.Compute.Batch.BatchNodePlacementPolicyType? policy = default(Azure.Compute.Batch.BatchNodePlacementPolicyType?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeRebootOptions BatchNodeRebootOptions(Azure.Compute.Batch.BatchNodeRebootKind? nodeRebootKind = default(Azure.Compute.Batch.BatchNodeRebootKind?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeReimageOptions BatchNodeReimageOptions(Azure.Compute.Batch.BatchNodeReimageOption? nodeReimageOption = default(Azure.Compute.Batch.BatchNodeReimageOption?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeRemoteLoginSettings BatchNodeRemoteLoginSettings(System.Net.IPAddress ipv6RemoteLoginIpAddress = null, int? ipv6RemoteLoginPort = default(int?), System.Net.IPAddress remoteLoginIpAddress = null, int remoteLoginPort = 0) { throw null; }
        public static Azure.Compute.Batch.BatchNodeRemoveOptions BatchNodeRemoveOptions(System.Collections.Generic.IEnumerable<string> nodeIds = null, System.TimeSpan? resizeTimeout = default(System.TimeSpan?), Azure.Compute.Batch.BatchNodeDeallocationOption? nodeDeallocationOption = default(Azure.Compute.Batch.BatchNodeDeallocationOption?)) { throw null; }
        public static Azure.Compute.Batch.BatchNodeUserCreateOptions BatchNodeUserCreateOptions(string name = null, bool? isAdmin = default(bool?), System.DateTimeOffset? expiryTime = default(System.DateTimeOffset?), string password = null, string sshPublicKey = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeUserUpdateOptions BatchNodeUserUpdateOptions(string password = null, System.DateTimeOffset? expiryTime = default(System.DateTimeOffset?), string sshPublicKey = null) { throw null; }
        public static Azure.Compute.Batch.BatchNodeVMExtension BatchNodeVMExtension(string provisioningState = null, Azure.Compute.Batch.VMExtension vmExtension = null, Azure.Compute.Batch.VMExtensionInstanceView instanceView = null) { throw null; }
        public static Azure.Compute.Batch.BatchOsDisk BatchOsDisk(Azure.Compute.Batch.BatchDiffDiskSettings ephemeralOSDiskSettings = null, Azure.Compute.Batch.CachingType? caching = default(Azure.Compute.Batch.CachingType?), int? diskSizeGB = default(int?), Azure.Compute.Batch.ManagedDisk managedDisk = null, bool? isWriteAcceleratorEnabled = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchPool BatchPool(string id, string displayName, System.Uri uri, Azure.ETag eTag, System.DateTimeOffset lastModified, System.DateTimeOffset creationTime, Azure.Compute.Batch.BatchPoolState state, System.DateTimeOffset stateTransitionTime, Azure.Compute.Batch.AllocationState? allocationState, System.DateTimeOffset? allocationStateTransitionTime, string vmSize, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration, System.TimeSpan? resizeTimeout, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResizeError> resizeErrors, int currentDedicatedNodes, int currentLowPriorityNodes, int? targetDedicatedNodes, int? targetLowPriorityNodes, bool? enableAutoScale, string autoScaleFormula, System.TimeSpan? autoScaleEvaluationInterval, Azure.Compute.Batch.AutoScaleRun autoScaleRun, bool? enableInterNodeCommunication, Azure.Compute.Batch.NetworkConfiguration networkConfiguration, Azure.Compute.Batch.BatchStartTask startTask, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences, int? taskSlotsPerNode, Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata, Azure.Compute.Batch.BatchPoolStatistics poolStatistics, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration, Azure.Compute.Batch.BatchPoolIdentity identity, Azure.Compute.Batch.UpgradePolicy upgradePolicy) { throw null; }
        public static Azure.Compute.Batch.BatchPool BatchPool(string id = null, string displayName = null, System.Uri uri = null, Azure.ETag eTag = default(Azure.ETag), System.DateTimeOffset lastModified = default(System.DateTimeOffset), System.DateTimeOffset creationTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchPoolState state = default(Azure.Compute.Batch.BatchPoolState), System.DateTimeOffset stateTransitionTime = default(System.DateTimeOffset), Azure.Compute.Batch.AllocationState? allocationState = default(Azure.Compute.Batch.AllocationState?), System.DateTimeOffset? allocationStateTransitionTime = default(System.DateTimeOffset?), string vmSize = null, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration = null, System.TimeSpan? resizeTimeout = default(System.TimeSpan?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResizeError> resizeErrors = null, int currentDedicatedNodes = 0, int currentLowPriorityNodes = 0, int? targetDedicatedNodes = default(int?), int? targetLowPriorityNodes = default(int?), bool? enableAutoScale = default(bool?), string autoScaleFormula = null, System.TimeSpan? autoScaleEvaluationInterval = default(System.TimeSpan?), Azure.Compute.Batch.AutoScaleRun autoScaleRun = null, bool? enableInterNodeCommunication = default(bool?), Azure.Compute.Batch.NetworkConfiguration networkConfiguration = null, Azure.Compute.Batch.BatchStartTask startTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, int? taskSlotsPerNode = default(int?), Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, Azure.Compute.Batch.BatchPoolStatistics poolStatistics = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration = null, Azure.Compute.Batch.BatchPoolIdentity identity = null, Azure.Compute.Batch.UpgradePolicy upgradePolicy = null, Azure.Compute.Batch.VirtualMachineSkuProfile vmSkuProfile = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolCreateOptions BatchPoolCreateOptions(string id, string displayName, string vmSize, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration, System.TimeSpan? resizeTimeout, int? targetDedicatedNodes, int? targetLowPriorityNodes, bool? enableAutoScale, string autoScaleFormula, System.TimeSpan? autoScaleEvaluationInterval, bool? enableInterNodeCommunication, Azure.Compute.Batch.NetworkConfiguration networkConfiguration, Azure.Compute.Batch.BatchStartTask startTask, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences, int? taskSlotsPerNode, Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration, Azure.Compute.Batch.UpgradePolicy upgradePolicy) { throw null; }
        public static Azure.Compute.Batch.BatchPoolCreateOptions BatchPoolCreateOptions(string id = null, string displayName = null, string vmSize = null, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration = null, System.TimeSpan? resizeTimeout = default(System.TimeSpan?), int? targetDedicatedNodes = default(int?), int? targetLowPriorityNodes = default(int?), bool? enableAutoScale = default(bool?), string autoScaleFormula = null, System.TimeSpan? autoScaleEvaluationInterval = default(System.TimeSpan?), bool? enableInterNodeCommunication = default(bool?), Azure.Compute.Batch.NetworkConfiguration networkConfiguration = null, Azure.Compute.Batch.BatchStartTask startTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, int? taskSlotsPerNode = default(int?), Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration = null, Azure.Compute.Batch.UpgradePolicy upgradePolicy = null, Azure.Compute.Batch.VirtualMachineSkuProfile vmSkuProfile = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolEnableAutoScaleOptions BatchPoolEnableAutoScaleOptions(string autoScaleFormula = null, System.TimeSpan? autoScaleEvaluationInterval = default(System.TimeSpan?)) { throw null; }
        public static Azure.Compute.Batch.BatchPoolEndpointConfiguration BatchPoolEndpointConfiguration(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchInboundNatPool> inboundNatPools = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolEvaluateAutoScaleOptions BatchPoolEvaluateAutoScaleOptions(string autoScaleFormula = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolIdentity BatchPoolIdentity(Azure.Compute.Batch.BatchPoolIdentityType type = default(Azure.Compute.Batch.BatchPoolIdentityType), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchUserAssignedIdentity> userAssignedIdentities = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolIdentityReference BatchPoolIdentityReference(Azure.Core.ResourceIdentifier resourceId = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolInfo BatchPoolInfo(string poolId = null, Azure.Compute.Batch.BatchAutoPoolSpecification autoPoolSpecification = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolNodeCounts BatchPoolNodeCounts(string poolId = null, Azure.Compute.Batch.BatchNodeCounts dedicated = null, Azure.Compute.Batch.BatchNodeCounts lowPriority = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolReplaceOptions BatchPoolReplaceOptions(Azure.Compute.Batch.BatchStartTask startTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolResizeOptions BatchPoolResizeOptions(int? targetDedicatedNodes = default(int?), int? targetLowPriorityNodes = default(int?), System.TimeSpan? resizeTimeout = default(System.TimeSpan?), Azure.Compute.Batch.BatchNodeDeallocationOption? nodeDeallocationOption = default(Azure.Compute.Batch.BatchNodeDeallocationOption?)) { throw null; }
        public static Azure.Compute.Batch.BatchPoolResourceStatistics BatchPoolResourceStatistics(System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), float avgCpuPercentage = 0f, float avgMemoryGiB = 0f, float peakMemoryGiB = 0f, float avgDiskGiB = 0f, float peakDiskGiB = 0f, long diskReadIops = (long)0, long diskWriteIops = (long)0, float diskReadGiB = 0f, float diskWriteGiB = 0f, float networkReadGiB = 0f, float networkWriteGiB = 0f) { throw null; }
        public static Azure.Compute.Batch.BatchPoolSpecification BatchPoolSpecification(string displayName = null, string vmSize = null, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration = null, int? taskSlotsPerNode = default(int?), Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy = null, System.TimeSpan? resizeTimeout = default(System.TimeSpan?), int? targetDedicatedNodes = default(int?), int? targetLowPriorityNodes = default(int?), bool? enableAutoScale = default(bool?), string autoScaleFormula = null, System.TimeSpan? autoScaleEvaluationInterval = default(System.TimeSpan?), bool? enableInterNodeCommunication = default(bool?), Azure.Compute.Batch.NetworkConfiguration networkConfiguration = null, Azure.Compute.Batch.BatchStartTask startTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration = null, Azure.Compute.Batch.UpgradePolicy upgradePolicy = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolStatistics BatchPoolStatistics(System.Uri uri = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchPoolUsageStatistics usageStatistics = null, Azure.Compute.Batch.BatchPoolResourceStatistics resourceStatistics = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolUpdateOptions BatchPoolUpdateOptions(string displayName, string vmSize, bool? enableInterNodeCommunication, Azure.Compute.Batch.BatchStartTask startTask, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration, int? taskSlotsPerNode, Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy, Azure.Compute.Batch.NetworkConfiguration networkConfiguration, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration, Azure.Compute.Batch.UpgradePolicy upgradePolicy) { throw null; }
        public static Azure.Compute.Batch.BatchPoolUpdateOptions BatchPoolUpdateOptions(string displayName = null, string vmSize = null, bool? enableInterNodeCommunication = default(bool?), Azure.Compute.Batch.BatchStartTask startTask = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchMetadataItem> metadata = null, Azure.Compute.Batch.VirtualMachineConfiguration virtualMachineConfiguration = null, int? taskSlotsPerNode = default(int?), Azure.Compute.Batch.BatchTaskSchedulingPolicy taskSchedulingPolicy = null, Azure.Compute.Batch.NetworkConfiguration networkConfiguration = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.UserAccount> userAccounts = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.MountConfiguration> mountConfiguration = null, Azure.Compute.Batch.UpgradePolicy upgradePolicy = null, Azure.Compute.Batch.VirtualMachineSkuProfile vmSkuProfile = null) { throw null; }
        public static Azure.Compute.Batch.BatchPoolUsageMetrics BatchPoolUsageMetrics(string poolId = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset endTime = default(System.DateTimeOffset), string vmSize = null, float totalCoreHours = 0f) { throw null; }
        public static Azure.Compute.Batch.BatchPoolUsageStatistics BatchPoolUsageStatistics(System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), System.TimeSpan dedicatedCoreTime = default(System.TimeSpan)) { throw null; }
        public static Azure.Compute.Batch.BatchPublicIpAddressConfiguration BatchPublicIpAddressConfiguration(Azure.Compute.Batch.IpAddressProvisioningType? ipAddressProvisioningType = default(Azure.Compute.Batch.IpAddressProvisioningType?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.IPFamily> ipFamilies = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> ipAddressIds = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.IPTag> ipTags = null) { throw null; }
        public static Azure.Compute.Batch.BatchStartTask BatchStartTask(string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, Azure.Compute.Batch.UserIdentity userIdentity = null, int? maxTaskRetryCount = default(int?), bool? waitForSuccess = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchStartTaskInfo BatchStartTaskInfo(Azure.Compute.Batch.BatchStartTaskState state = default(Azure.Compute.Batch.BatchStartTaskState), System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), int? exitCode = default(int?), Azure.Compute.Batch.BatchTaskContainerExecutionInfo containerInfo = null, Azure.Compute.Batch.BatchTaskFailureInfo failureInfo = null, int retryCount = 0, System.DateTimeOffset? lastRetryTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchTaskExecutionResult? result = default(Azure.Compute.Batch.BatchTaskExecutionResult?)) { throw null; }
        public static Azure.Compute.Batch.BatchSubtask BatchSubtask(int? id = default(int?), Azure.Compute.Batch.BatchNodeInfo nodeInfo = null, System.DateTimeOffset? startTime = default(System.DateTimeOffset?), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), int? exitCode = default(int?), Azure.Compute.Batch.BatchTaskContainerExecutionInfo containerInfo = null, Azure.Compute.Batch.BatchTaskFailureInfo failureInfo = null, Azure.Compute.Batch.BatchSubtaskState? state = default(Azure.Compute.Batch.BatchSubtaskState?), System.DateTimeOffset? stateTransitionTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchSubtaskState? previousState = default(Azure.Compute.Batch.BatchSubtaskState?), System.DateTimeOffset? previousStateTransitionTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchTaskExecutionResult? result = default(Azure.Compute.Batch.BatchTaskExecutionResult?)) { throw null; }
        public static Azure.Compute.Batch.BatchSupportedImage BatchSupportedImage(string nodeAgentSkuId = null, Azure.Compute.Batch.BatchVmImageReference imageReference = null, Azure.Compute.Batch.OSType osType = default(Azure.Compute.Batch.OSType), System.Collections.Generic.IEnumerable<string> capabilities = null, System.DateTimeOffset? batchSupportEndOfLife = default(System.DateTimeOffset?), Azure.Compute.Batch.ImageVerificationType verificationType = default(Azure.Compute.Batch.ImageVerificationType)) { throw null; }
        public static Azure.Compute.Batch.BatchTask BatchTask(string id = null, string displayName = null, System.Uri uri = null, Azure.ETag eTag = default(Azure.ETag), System.DateTimeOffset lastModified = default(System.DateTimeOffset), System.DateTimeOffset creationTime = default(System.DateTimeOffset), Azure.Compute.Batch.ExitConditions exitConditions = null, Azure.Compute.Batch.BatchTaskState state = default(Azure.Compute.Batch.BatchTaskState), System.DateTimeOffset stateTransitionTime = default(System.DateTimeOffset), Azure.Compute.Batch.BatchTaskState? previousState = default(Azure.Compute.Batch.BatchTaskState?), System.DateTimeOffset? previousStateTransitionTime = default(System.DateTimeOffset?), string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.OutputFile> outputFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, Azure.Compute.Batch.BatchAffinityInfo affinityInfo = null, Azure.Compute.Batch.BatchTaskConstraints constraints = null, int? requiredSlots = default(int?), Azure.Compute.Batch.UserIdentity userIdentity = null, Azure.Compute.Batch.BatchTaskExecutionInfo executionInfo = null, Azure.Compute.Batch.BatchNodeInfo nodeInfo = null, Azure.Compute.Batch.MultiInstanceSettings multiInstanceSettings = null, Azure.Compute.Batch.BatchTaskStatistics taskStatistics = null, Azure.Compute.Batch.BatchTaskDependencies dependsOn = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskConstraints BatchTaskConstraints(System.TimeSpan? maxWallClockTime = default(System.TimeSpan?), System.TimeSpan? retentionTime = default(System.TimeSpan?), int? maxTaskRetryCount = default(int?)) { throw null; }
        public static Azure.Compute.Batch.BatchTaskContainerExecutionInfo BatchTaskContainerExecutionInfo(string containerId = null, string state = null, string error = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskContainerSettings BatchTaskContainerSettings(string containerRunOptions = null, string imageName = null, Azure.Compute.Batch.ContainerRegistryReference registry = null, Azure.Compute.Batch.ContainerWorkingDirectory? workingDirectory = default(Azure.Compute.Batch.ContainerWorkingDirectory?), System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ContainerHostBatchBindMountEntry> containerHostBatchBindMounts = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskCounts BatchTaskCounts(int active = 0, int running = 0, int completed = 0, int succeeded = 0, int failed = 0) { throw null; }
        public static Azure.Compute.Batch.BatchTaskCountsResult BatchTaskCountsResult(Azure.Compute.Batch.BatchTaskCounts taskCounts = null, Azure.Compute.Batch.BatchTaskSlotCounts taskSlotCounts = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskCreateOptions BatchTaskCreateOptions(string id = null, string displayName = null, Azure.Compute.Batch.ExitConditions exitConditions = null, string commandLine = null, Azure.Compute.Batch.BatchTaskContainerSettings containerSettings = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> resourceFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.OutputFile> outputFiles = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.EnvironmentSetting> environmentSettings = null, Azure.Compute.Batch.BatchAffinityInfo affinityInfo = null, Azure.Compute.Batch.BatchTaskConstraints constraints = null, int? requiredSlots = default(int?), Azure.Compute.Batch.UserIdentity userIdentity = null, Azure.Compute.Batch.MultiInstanceSettings multiInstanceSettings = null, Azure.Compute.Batch.BatchTaskDependencies dependsOn = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchApplicationPackageReference> applicationPackageReferences = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskCreateResult BatchTaskCreateResult(Azure.Compute.Batch.BatchTaskAddStatus status = default(Azure.Compute.Batch.BatchTaskAddStatus), string taskId = null, Azure.ETag? eTag = default(Azure.ETag?), System.DateTimeOffset? lastModified = default(System.DateTimeOffset?), string location = null, Azure.Compute.Batch.BatchError error = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskDependencies BatchTaskDependencies(System.Collections.Generic.IEnumerable<string> taskIds = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskIdRange> taskIdRanges = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskExecutionInfo BatchTaskExecutionInfo(System.DateTimeOffset? startTime = default(System.DateTimeOffset?), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), int? exitCode = default(int?), Azure.Compute.Batch.BatchTaskContainerExecutionInfo containerInfo = null, Azure.Compute.Batch.BatchTaskFailureInfo failureInfo = null, int retryCount = 0, System.DateTimeOffset? lastRetryTime = default(System.DateTimeOffset?), int requeueCount = 0, System.DateTimeOffset? lastRequeueTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchTaskExecutionResult? result = default(Azure.Compute.Batch.BatchTaskExecutionResult?)) { throw null; }
        public static Azure.Compute.Batch.BatchTaskFailureInfo BatchTaskFailureInfo(Azure.Compute.Batch.BatchErrorSourceCategory category = default(Azure.Compute.Batch.BatchErrorSourceCategory), string code = null, string message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNameValuePair> details = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskGroup BatchTaskGroup(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchTaskCreateOptions> tasks = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskIdRange BatchTaskIdRange(int start = 0, int end = 0) { throw null; }
        public static Azure.Compute.Batch.BatchTaskInfo BatchTaskInfo(System.Uri taskUri = null, string jobId = null, string taskId = null, int? subtaskId = default(int?), Azure.Compute.Batch.BatchTaskState taskState = default(Azure.Compute.Batch.BatchTaskState), Azure.Compute.Batch.BatchTaskExecutionInfo executionInfo = null) { throw null; }
        public static Azure.Compute.Batch.BatchTaskSchedulingPolicy BatchTaskSchedulingPolicy(Azure.Compute.Batch.BatchJobDefaultOrder? jobDefaultOrder = default(Azure.Compute.Batch.BatchJobDefaultOrder?), Azure.Compute.Batch.BatchNodeFillType nodeFillType = default(Azure.Compute.Batch.BatchNodeFillType)) { throw null; }
        public static Azure.Compute.Batch.BatchTaskSlotCounts BatchTaskSlotCounts(int active = 0, int running = 0, int completed = 0, int succeeded = 0, int failed = 0) { throw null; }
        public static Azure.Compute.Batch.BatchTaskStatistics BatchTaskStatistics(System.Uri uri = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset lastUpdateTime = default(System.DateTimeOffset), System.TimeSpan userCpuTime = default(System.TimeSpan), System.TimeSpan kernelCpuTime = default(System.TimeSpan), System.TimeSpan wallClockTime = default(System.TimeSpan), long readIops = (long)0, long writeIops = (long)0, float readIoGiB = 0f, float writeIoGiB = 0f, System.TimeSpan waitTime = default(System.TimeSpan)) { throw null; }
        public static Azure.Compute.Batch.BatchUefiSettings BatchUefiSettings(bool? secureBootEnabled = default(bool?), bool? vTpmEnabled = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.BatchUserAssignedIdentity BatchUserAssignedIdentity(Azure.Core.ResourceIdentifier resourceId = null, string clientId = null, string principalId = null) { throw null; }
        public static Azure.Compute.Batch.BatchVmDiskSecurityProfile BatchVmDiskSecurityProfile(Azure.Compute.Batch.SecurityEncryptionTypes? securityEncryptionType = default(Azure.Compute.Batch.SecurityEncryptionTypes?)) { throw null; }
        public static Azure.Compute.Batch.BatchVmImageReference BatchVmImageReference(string publisher = null, string offer = null, string sku = null, string version = null, Azure.Core.ResourceIdentifier virtualMachineImageId = null, string exactVersion = null, string sharedGalleryImageId = null, string communityGalleryImageId = null) { throw null; }
        public static Azure.Compute.Batch.CifsMountConfiguration CifsMountConfiguration(string username = null, string source = null, string relativeMountPath = null, string mountOptions = null, string password = null) { throw null; }
        public static Azure.Compute.Batch.ContainerHostBatchBindMountEntry ContainerHostBatchBindMountEntry(Azure.Compute.Batch.ContainerHostDataPath? source = default(Azure.Compute.Batch.ContainerHostDataPath?), bool? isReadOnly = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.ContainerRegistryReference ContainerRegistryReference(string username, string password, System.Uri registryServerUri, Azure.Compute.Batch.BatchNodeIdentityReference identityReference) { throw null; }
        public static Azure.Compute.Batch.ContainerRegistryReference ContainerRegistryReference(string username = null, string password = null, System.Uri registryServerUri = null, Azure.Compute.Batch.BatchNodeIdentityReference identityReference = null, string registryServer = null) { throw null; }
        public static Azure.Compute.Batch.DataDisk DataDisk(int logicalUnitNumber = 0, Azure.Compute.Batch.CachingType? caching = default(Azure.Compute.Batch.CachingType?), int diskSizeGb = 0, Azure.Compute.Batch.ManagedDisk managedDisk = null) { throw null; }
        public static Azure.Compute.Batch.DiskCustomerManagedKey DiskCustomerManagedKey(Azure.Compute.Batch.BatchPoolIdentityReference identityReference = null, System.Uri keyUri = null, bool? rotationToLatestKeyVersionEnabled = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.DiskEncryptionConfiguration DiskEncryptionConfiguration(Azure.Compute.Batch.DiskCustomerManagedKey customerManagedKey = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.DiskEncryptionTarget> targets = null) { throw null; }
        public static Azure.Compute.Batch.DiskEncryptionSetParameters DiskEncryptionSetParameters(Azure.Core.ResourceIdentifier id = null) { throw null; }
        public static Azure.Compute.Batch.EnvironmentSetting EnvironmentSetting(string name = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.ExitCodeMapping ExitCodeMapping(int code = 0, Azure.Compute.Batch.ExitOptions exitOptions = null) { throw null; }
        public static Azure.Compute.Batch.ExitCodeRangeMapping ExitCodeRangeMapping(int start = 0, int end = 0, Azure.Compute.Batch.ExitOptions exitOptions = null) { throw null; }
        public static Azure.Compute.Batch.ExitConditions ExitConditions(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ExitCodeMapping> exitCodes = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ExitCodeRangeMapping> exitCodeRanges = null, Azure.Compute.Batch.ExitOptions preProcessingError = null, Azure.Compute.Batch.ExitOptions fileUploadError = null, Azure.Compute.Batch.ExitOptions defaultExitOptions = null) { throw null; }
        public static Azure.Compute.Batch.ExitOptions ExitOptions(Azure.Compute.Batch.BatchJobActionKind? jobAction = default(Azure.Compute.Batch.BatchJobActionKind?), Azure.Compute.Batch.DependencyAction? dependencyAction = default(Azure.Compute.Batch.DependencyAction?)) { throw null; }
        public static Azure.Compute.Batch.FileProperties FileProperties(System.DateTimeOffset? creationTime = default(System.DateTimeOffset?), System.DateTimeOffset lastModified = default(System.DateTimeOffset), long contentLength = (long)0, string contentType = null, string fileMode = null) { throw null; }
        public static Azure.Compute.Batch.HardwareProfile HardwareProfile(Azure.Compute.Batch.VirtualMachineSizeProperties vmSizeProperties = null) { throw null; }
        public static Azure.Compute.Batch.HostEndpointSettings HostEndpointSettings(string inVmAccessControlProfileReferenceId = null, Azure.Compute.Batch.HostEndpointSettingsModeType? mode = default(Azure.Compute.Batch.HostEndpointSettingsModeType?)) { throw null; }
        public static Azure.Compute.Batch.InboundEndpoint InboundEndpoint(string name = null, Azure.Compute.Batch.InboundEndpointProtocol protocol = default(Azure.Compute.Batch.InboundEndpointProtocol), System.Net.IPAddress publicIpAddress = null, string publicFqdn = null, int frontendPort = 0, int backendPort = 0) { throw null; }
        public static Azure.Compute.Batch.InstanceViewStatus InstanceViewStatus(string code = null, string displayStatus = null, Azure.Compute.Batch.StatusLevelTypes? level = default(Azure.Compute.Batch.StatusLevelTypes?), string message = null, System.DateTimeOffset? time = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.Compute.Batch.IPTag IPTag(string ipTagType = null, string tag = null) { throw null; }
        public static Azure.Compute.Batch.LinuxUserConfiguration LinuxUserConfiguration(int? uid = default(int?), int? gid = default(int?), string sshPrivateKey = null) { throw null; }
        public static Azure.Compute.Batch.ManagedDisk ManagedDisk(Azure.Compute.Batch.DiskEncryptionSetParameters diskEncryptionSet = null, Azure.Compute.Batch.StorageAccountType? storageAccountType = default(Azure.Compute.Batch.StorageAccountType?), Azure.Compute.Batch.BatchVmDiskSecurityProfile securityProfile = null) { throw null; }
        public static Azure.Compute.Batch.MaxInstancePercentPerZonePolicy MaxInstancePercentPerZonePolicy(bool? enabled = default(bool?), int value = 0) { throw null; }
        public static Azure.Compute.Batch.MountConfiguration MountConfiguration(Azure.Compute.Batch.AzureBlobFileSystemConfiguration azureBlobFileSystemConfiguration = null, Azure.Compute.Batch.NfsMountConfiguration nfsMountConfiguration = null, Azure.Compute.Batch.CifsMountConfiguration cifsMountConfiguration = null, Azure.Compute.Batch.AzureFileShareConfiguration azureFileShareConfiguration = null) { throw null; }
        public static Azure.Compute.Batch.MultiInstanceSettings MultiInstanceSettings(int? numberOfInstances = default(int?), string coordinationCommandLine = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.ResourceFile> commonResourceFiles = null) { throw null; }
        public static Azure.Compute.Batch.NetworkConfiguration NetworkConfiguration(string subnetId = null, Azure.Compute.Batch.DynamicVNetAssignmentScope? dynamicVnetAssignmentScope = default(Azure.Compute.Batch.DynamicVNetAssignmentScope?), Azure.Compute.Batch.BatchPoolEndpointConfiguration endpointConfiguration = null, Azure.Compute.Batch.BatchPublicIpAddressConfiguration publicIpAddressConfiguration = null, bool? enableAcceleratedNetworking = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.NetworkSecurityGroupRule NetworkSecurityGroupRule(int priority = 0, Azure.Compute.Batch.NetworkSecurityGroupRuleAccess access = default(Azure.Compute.Batch.NetworkSecurityGroupRuleAccess), string sourceAddressPrefix = null, System.Collections.Generic.IEnumerable<string> sourcePortRanges = null) { throw null; }
        public static Azure.Compute.Batch.NfsMountConfiguration NfsMountConfiguration(string source = null, string relativeMountPath = null, string mountOptions = null) { throw null; }
        public static Azure.Compute.Batch.OutputFile OutputFile(string filePattern = null, Azure.Compute.Batch.OutputFileDestination destination = null, Azure.Compute.Batch.OutputFileUploadConfig uploadOptions = null) { throw null; }
        public static Azure.Compute.Batch.OutputFileBlobContainerDestination OutputFileBlobContainerDestination(string path = null, System.Uri containerUri = null, Azure.Compute.Batch.BatchNodeIdentityReference identityReference = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.OutputFileUploadHeader> uploadHeaders = null) { throw null; }
        public static Azure.Compute.Batch.OutputFileDestination OutputFileDestination(Azure.Compute.Batch.OutputFileBlobContainerDestination container = null) { throw null; }
        public static Azure.Compute.Batch.OutputFileUploadConfig OutputFileUploadConfig(Azure.Compute.Batch.OutputFileUploadCondition uploadCondition = default(Azure.Compute.Batch.OutputFileUploadCondition)) { throw null; }
        public static Azure.Compute.Batch.OutputFileUploadHeader OutputFileUploadHeader(string name = null, string value = null) { throw null; }
        public static Azure.Compute.Batch.ProxyAgentSettings ProxyAgentSettings(bool? enabled = default(bool?), Azure.Compute.Batch.HostEndpointSettings imds = null, Azure.Compute.Batch.HostEndpointSettings wireServer = null) { throw null; }
        public static Azure.Compute.Batch.RecentBatchJob RecentBatchJob(string id = null, System.Uri uri = null) { throw null; }
        public static Azure.Compute.Batch.ResiliencyPolicy ResiliencyPolicy(Azure.Compute.Batch.ZoneAllocationPolicy zoneAllocationPolicy = null) { throw null; }
        public static Azure.Compute.Batch.ResizeError ResizeError(string code = null, string message = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.BatchNameValuePair> values = null) { throw null; }
        public static Azure.Compute.Batch.ResourceFile ResourceFile(string autoStorageContainerName = null, System.Uri storageContainerUri = null, System.Uri httpUri = null, string blobPrefix = null, string filePath = null, string fileMode = null, Azure.Compute.Batch.BatchNodeIdentityReference identityReference = null) { throw null; }
        public static Azure.Compute.Batch.RollingUpgradePolicy RollingUpgradePolicy(bool? isCrossZoneUpgradeEnabled = default(bool?), int? maxBatchInstancePercent = default(int?), int? maxUnhealthyInstancePercent = default(int?), int? maxUnhealthyUpgradedInstancePercent = default(int?), System.TimeSpan? pauseTimeBetweenBatches = default(System.TimeSpan?), bool? prioritizeUnhealthyInstances = default(bool?), bool? rollbackFailedInstancesOnPolicyBreach = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.SecurityProfile SecurityProfile(bool? isEncryptedAtHost = default(bool?), Azure.Compute.Batch.ProxyAgentSettings proxyAgentSettings = null, Azure.Compute.Batch.SecurityTypes? securityType = default(Azure.Compute.Batch.SecurityTypes?), Azure.Compute.Batch.BatchUefiSettings uefiSettings = null) { throw null; }
        public static Azure.Compute.Batch.ServiceArtifactReference ServiceArtifactReference(string id = null) { throw null; }
        public static Azure.Compute.Batch.UpgradePolicy UpgradePolicy(Azure.Compute.Batch.UpgradeMode mode = default(Azure.Compute.Batch.UpgradeMode), Azure.Compute.Batch.AutomaticOsUpgradePolicy automaticOsUpgradePolicy = null, Azure.Compute.Batch.RollingUpgradePolicy rollingUpgradePolicy = null) { throw null; }
        public static Azure.Compute.Batch.UploadBatchServiceLogsOptions UploadBatchServiceLogsOptions(System.Uri containerUri = null, System.DateTimeOffset startTime = default(System.DateTimeOffset), System.DateTimeOffset? endTime = default(System.DateTimeOffset?), Azure.Compute.Batch.BatchNodeIdentityReference identityReference = null) { throw null; }
        public static Azure.Compute.Batch.UploadBatchServiceLogsResult UploadBatchServiceLogsResult(string virtualDirectoryName = null, int numberOfFilesUploaded = 0) { throw null; }
        public static Azure.Compute.Batch.UserAccount UserAccount(string name = null, string password = null, Azure.Compute.Batch.ElevationLevel? elevationLevel = default(Azure.Compute.Batch.ElevationLevel?), Azure.Compute.Batch.LinuxUserConfiguration linuxUserConfiguration = null, Azure.Compute.Batch.WindowsUserConfiguration windowsUserConfiguration = null) { throw null; }
        public static Azure.Compute.Batch.UserIdentity UserIdentity(string username = null, Azure.Compute.Batch.AutoUserSpecification autoUser = null) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration(Azure.Compute.Batch.BatchVmImageReference imageReference, string nodeAgentSkuId, Azure.Compute.Batch.WindowsConfiguration windowsConfiguration, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.DataDisk> dataDisks, string licenseType, Azure.Compute.Batch.BatchContainerConfiguration containerConfiguration, Azure.Compute.Batch.DiskEncryptionConfiguration diskEncryptionConfiguration, Azure.Compute.Batch.BatchNodePlacementConfiguration nodePlacementConfiguration, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.VMExtension> extensions, Azure.Compute.Batch.BatchOsDisk osDisk, Azure.Compute.Batch.SecurityProfile securityProfile, Azure.Compute.Batch.ServiceArtifactReference serviceArtifactReference) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineConfiguration VirtualMachineConfiguration(Azure.Compute.Batch.BatchVmImageReference imageReference = null, string nodeAgentSkuId = null, Azure.Compute.Batch.WindowsConfiguration windowsConfiguration = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.DataDisk> dataDisks = null, string licenseType = null, Azure.Compute.Batch.BatchContainerConfiguration containerConfiguration = null, Azure.Compute.Batch.DiskEncryptionConfiguration diskEncryptionConfiguration = null, Azure.Compute.Batch.BatchNodePlacementConfiguration nodePlacementConfiguration = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.VMExtension> extensions = null, Azure.Compute.Batch.BatchOsDisk osDisk = null, Azure.Compute.Batch.SecurityProfile securityProfile = null, Azure.Compute.Batch.ServiceArtifactReference serviceArtifactReference = null, Azure.Compute.Batch.HardwareProfile hardwareProfile = null, Azure.Compute.Batch.ZonePlacement placement = null, Azure.Compute.Batch.ResiliencyPolicy resiliencyPolicy = null) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineInfo VirtualMachineInfo(Azure.Compute.Batch.BatchVmImageReference imageReference = null, string scaleSetVmResourceId = null) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineSizeProperties VirtualMachineSizeProperties(int? vCpusAvailable = default(int?), int? vCpusPerCore = default(int?)) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineSkuProfile VirtualMachineSkuProfile(System.Collections.Generic.IEnumerable<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize> vmSizes = null, Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy? allocationStrategy = default(Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy?)) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineSkuProfileVmSize VirtualMachineSkuProfileVmSize(string name = null, int? rank = default(int?)) { throw null; }
        public static Azure.Compute.Batch.VMExtension VMExtension(string name = null, string publisher = null, string type = null, string typeHandlerVersion = null, bool? isMinorVersionAutoUpgradeEnabled = default(bool?), bool? isAutomaticUpgradeEnabled = default(bool?), System.Collections.Generic.IDictionary<string, string> settings = null, System.Collections.Generic.IDictionary<string, string> protectedSettings = null, System.Collections.Generic.IEnumerable<string> provisionAfterExtensions = null) { throw null; }
        public static Azure.Compute.Batch.VMExtensionInstanceView VMExtensionInstanceView(string name = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.InstanceViewStatus> statuses = null, System.Collections.Generic.IEnumerable<Azure.Compute.Batch.InstanceViewStatus> subStatuses = null) { throw null; }
        public static Azure.Compute.Batch.WindowsConfiguration WindowsConfiguration(bool? enableAutomaticUpdates = default(bool?)) { throw null; }
        public static Azure.Compute.Batch.WindowsUserConfiguration WindowsUserConfiguration(Azure.Compute.Batch.LoginMode? loginMode = default(Azure.Compute.Batch.LoginMode?)) { throw null; }
        public static Azure.Compute.Batch.ZoneAllocationPolicy ZoneAllocationPolicy(int? maxZoneCount = default(int?), Azure.Compute.Batch.MaxInstancePercentPerZonePolicy maxInstancePercentPerZonePolicy = null) { throw null; }
        public static Azure.Compute.Batch.ZonePlacement ZonePlacement(Azure.Compute.Batch.ZonePlacementPolicyType zonePlacementPolicy = default(Azure.Compute.Batch.ZonePlacementPolicyType)) { throw null; }
    }
    public partial class ContainerHostBatchBindMountEntry : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>
    {
        public ContainerHostBatchBindMountEntry() { }
        public bool? IsReadOnly { get { throw null; } set { } }
        public Azure.Compute.Batch.ContainerHostDataPath? Source { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ContainerHostBatchBindMountEntry JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ContainerHostBatchBindMountEntry PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ContainerHostBatchBindMountEntry System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ContainerHostBatchBindMountEntry System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerHostBatchBindMountEntry>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerHostDataPath : System.IEquatable<Azure.Compute.Batch.ContainerHostDataPath>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerHostDataPath(string value) { throw null; }
        public static Azure.Compute.Batch.ContainerHostDataPath Applications { get { throw null; } }
        public static Azure.Compute.Batch.ContainerHostDataPath JobPrep { get { throw null; } }
        public static Azure.Compute.Batch.ContainerHostDataPath Shared { get { throw null; } }
        public static Azure.Compute.Batch.ContainerHostDataPath Startup { get { throw null; } }
        public static Azure.Compute.Batch.ContainerHostDataPath Task { get { throw null; } }
        public static Azure.Compute.Batch.ContainerHostDataPath VfsMounts { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ContainerHostDataPath other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ContainerHostDataPath left, Azure.Compute.Batch.ContainerHostDataPath right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerHostDataPath (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerHostDataPath? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ContainerHostDataPath left, Azure.Compute.Batch.ContainerHostDataPath right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerRegistryReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerRegistryReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerRegistryReference>
    {
        public ContainerRegistryReference() { }
        public Azure.Compute.Batch.BatchNodeIdentityReference IdentityReference { get { throw null; } set { } }
        public string Password { get { throw null; } set { } }
        public string RegistryServer { get { throw null; } set { } }
        public System.Uri RegistryServerUri { get { throw null; } set { } }
        public string Username { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ContainerRegistryReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ContainerRegistryReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ContainerRegistryReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerRegistryReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ContainerRegistryReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ContainerRegistryReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerRegistryReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerRegistryReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ContainerRegistryReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerType : System.IEquatable<Azure.Compute.Batch.ContainerType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerType(string value) { throw null; }
        public static Azure.Compute.Batch.ContainerType CriCompatible { get { throw null; } }
        public static Azure.Compute.Batch.ContainerType DockerCompatible { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ContainerType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ContainerType left, Azure.Compute.Batch.ContainerType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ContainerType left, Azure.Compute.Batch.ContainerType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerWorkingDirectory : System.IEquatable<Azure.Compute.Batch.ContainerWorkingDirectory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerWorkingDirectory(string value) { throw null; }
        public static Azure.Compute.Batch.ContainerWorkingDirectory ContainerImageDefault { get { throw null; } }
        public static Azure.Compute.Batch.ContainerWorkingDirectory TaskWorkingDirectory { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ContainerWorkingDirectory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ContainerWorkingDirectory left, Azure.Compute.Batch.ContainerWorkingDirectory right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerWorkingDirectory (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ContainerWorkingDirectory? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ContainerWorkingDirectory left, Azure.Compute.Batch.ContainerWorkingDirectory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CreateTaskResult
    {
        internal CreateTaskResult() { }
        public Azure.Compute.Batch.BatchTaskCreateResult BatchTaskResult { get { throw null; } }
        public int RetryCount { get { throw null; } }
        public Azure.Compute.Batch.BatchTaskCreateOptions Task { get { throw null; } }
        public override string ToString() { throw null; }
    }
    public enum CreateTaskResultStatus
    {
        Success = 0,
        Failure = 1,
        Retry = 2,
    }
    public partial class CreateTasksOptions
    {
        public CreateTasksOptions(int maxDegreeOfParallelism = 1, int maxTimeBetweenCallsInSeconds = 30, Azure.Compute.Batch.TaskResultHandler createTaskResultHandler = null, bool returnBatchTaskAddResults = false) { }
        public Azure.Compute.Batch.TaskResultHandler CreateTaskResultHandler { get { throw null; } set { } }
        public int MaxDegreeOfParallelism { get { throw null; } set { } }
        public int MaxTimeBetweenCallsInSeconds { get { throw null; } set { } }
        public bool ReturnBatchTaskCreateResults { get { throw null; } set { } }
    }
    public partial class CreateTasksResult
    {
        public CreateTasksResult(System.Collections.Generic.List<Azure.Compute.Batch.BatchTaskCreateResult> batchTaskCreateResults) { }
        public System.Collections.Generic.List<Azure.Compute.Batch.BatchTaskCreateResult> BatchTaskCreateResults { get { throw null; } }
        public int FailCount { get { throw null; } set { } }
        public int PassCount { get { throw null; } set { } }
    }
    public partial class DataDisk : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DataDisk>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DataDisk>
    {
        public DataDisk(int logicalUnitNumber, int diskSizeGb) { }
        public Azure.Compute.Batch.CachingType? Caching { get { throw null; } set { } }
        public int DiskSizeGb { get { throw null; } set { } }
        public int LogicalUnitNumber { get { throw null; } set { } }
        public Azure.Compute.Batch.ManagedDisk ManagedDisk { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.DataDisk JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.DataDisk PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.DataDisk System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DataDisk>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DataDisk>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.DataDisk System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DataDisk>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DataDisk>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DataDisk>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DeallocateNodeOperation : Azure.Operation<Azure.Compute.Batch.BatchNode>
    {
        protected DeallocateNodeOperation() { }
        public DeallocateNodeOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchNode Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response<Azure.Compute.Batch.BatchNode> WaitForCompletion(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response<Azure.Compute.Batch.BatchNode>> WaitForCompletionAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DefaultCreateTaskResultHandler : Azure.Compute.Batch.TaskResultHandler
    {
        public DefaultCreateTaskResultHandler() { }
        public override Azure.Compute.Batch.CreateTaskResultStatus HandleTaskResult(Azure.Compute.Batch.CreateTaskResult taskResult, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public partial class DeleteJobOperation : Azure.Operation<bool>
    {
        protected DeleteJobOperation() { }
        public DeleteJobOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override bool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DeleteJobScheduleOperation : Azure.Operation<bool>
    {
        protected DeleteJobScheduleOperation() { }
        public DeleteJobScheduleOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override bool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DeletePoolOperation : Azure.Operation<bool>
    {
        protected DeletePoolOperation() { }
        public DeletePoolOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override bool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DependencyAction : System.IEquatable<Azure.Compute.Batch.DependencyAction>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DependencyAction(string value) { throw null; }
        public static Azure.Compute.Batch.DependencyAction Block { get { throw null; } }
        public static Azure.Compute.Batch.DependencyAction Satisfy { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.DependencyAction other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.DependencyAction left, Azure.Compute.Batch.DependencyAction right) { throw null; }
        public static implicit operator Azure.Compute.Batch.DependencyAction (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.DependencyAction? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.DependencyAction left, Azure.Compute.Batch.DependencyAction right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DiffDiskPlacement : System.IEquatable<Azure.Compute.Batch.DiffDiskPlacement>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DiffDiskPlacement(string value) { throw null; }
        public static Azure.Compute.Batch.DiffDiskPlacement CacheDisk { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.DiffDiskPlacement other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.DiffDiskPlacement left, Azure.Compute.Batch.DiffDiskPlacement right) { throw null; }
        public static implicit operator Azure.Compute.Batch.DiffDiskPlacement (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.DiffDiskPlacement? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.DiffDiskPlacement left, Azure.Compute.Batch.DiffDiskPlacement right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DisableBatchJobOption : System.IEquatable<Azure.Compute.Batch.DisableBatchJobOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DisableBatchJobOption(string value) { throw null; }
        public static Azure.Compute.Batch.DisableBatchJobOption Requeue { get { throw null; } }
        public static Azure.Compute.Batch.DisableBatchJobOption Terminate { get { throw null; } }
        public static Azure.Compute.Batch.DisableBatchJobOption Wait { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.DisableBatchJobOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.DisableBatchJobOption left, Azure.Compute.Batch.DisableBatchJobOption right) { throw null; }
        public static implicit operator Azure.Compute.Batch.DisableBatchJobOption (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.DisableBatchJobOption? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.DisableBatchJobOption left, Azure.Compute.Batch.DisableBatchJobOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DisableJobOperation : Azure.Operation<Azure.Compute.Batch.BatchJob>
    {
        protected DisableJobOperation() { }
        public DisableJobOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchJob Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DiskCustomerManagedKey : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskCustomerManagedKey>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskCustomerManagedKey>
    {
        public DiskCustomerManagedKey() { }
        public Azure.Compute.Batch.BatchPoolIdentityReference IdentityReference { get { throw null; } set { } }
        public System.Uri KeyUri { get { throw null; } set { } }
        public bool? RotationToLatestKeyVersionEnabled { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.DiskCustomerManagedKey JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.DiskCustomerManagedKey PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.DiskCustomerManagedKey System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskCustomerManagedKey>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskCustomerManagedKey>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.DiskCustomerManagedKey System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskCustomerManagedKey>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskCustomerManagedKey>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskCustomerManagedKey>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DiskEncryptionConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionConfiguration>
    {
        public DiskEncryptionConfiguration() { }
        public Azure.Compute.Batch.DiskCustomerManagedKey CustomerManagedKey { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.DiskEncryptionTarget> Targets { get { throw null; } }
        protected virtual Azure.Compute.Batch.DiskEncryptionConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.DiskEncryptionConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.DiskEncryptionConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.DiskEncryptionConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DiskEncryptionSetParameters : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionSetParameters>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionSetParameters>
    {
        public DiskEncryptionSetParameters() { }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.DiskEncryptionSetParameters JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.DiskEncryptionSetParameters PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.DiskEncryptionSetParameters System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionSetParameters>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.DiskEncryptionSetParameters>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.DiskEncryptionSetParameters System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionSetParameters>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionSetParameters>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.DiskEncryptionSetParameters>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DiskEncryptionTarget : System.IEquatable<Azure.Compute.Batch.DiskEncryptionTarget>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DiskEncryptionTarget(string value) { throw null; }
        public static Azure.Compute.Batch.DiskEncryptionTarget OsDisk { get { throw null; } }
        public static Azure.Compute.Batch.DiskEncryptionTarget TemporaryDisk { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.DiskEncryptionTarget other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.DiskEncryptionTarget left, Azure.Compute.Batch.DiskEncryptionTarget right) { throw null; }
        public static implicit operator Azure.Compute.Batch.DiskEncryptionTarget (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.DiskEncryptionTarget? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.DiskEncryptionTarget left, Azure.Compute.Batch.DiskEncryptionTarget right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DynamicVNetAssignmentScope : System.IEquatable<Azure.Compute.Batch.DynamicVNetAssignmentScope>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DynamicVNetAssignmentScope(string value) { throw null; }
        public static Azure.Compute.Batch.DynamicVNetAssignmentScope Job { get { throw null; } }
        public static Azure.Compute.Batch.DynamicVNetAssignmentScope None { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.DynamicVNetAssignmentScope other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.DynamicVNetAssignmentScope left, Azure.Compute.Batch.DynamicVNetAssignmentScope right) { throw null; }
        public static implicit operator Azure.Compute.Batch.DynamicVNetAssignmentScope (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.DynamicVNetAssignmentScope? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.DynamicVNetAssignmentScope left, Azure.Compute.Batch.DynamicVNetAssignmentScope right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ElevationLevel : System.IEquatable<Azure.Compute.Batch.ElevationLevel>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ElevationLevel(string value) { throw null; }
        public static Azure.Compute.Batch.ElevationLevel Admin { get { throw null; } }
        public static Azure.Compute.Batch.ElevationLevel NonAdmin { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ElevationLevel other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ElevationLevel left, Azure.Compute.Batch.ElevationLevel right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ElevationLevel (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ElevationLevel? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ElevationLevel left, Azure.Compute.Batch.ElevationLevel right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EnableJobOperation : Azure.Operation<Azure.Compute.Batch.BatchJob>
    {
        protected EnableJobOperation() { }
        public EnableJobOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchJob Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class EnvironmentSetting : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.EnvironmentSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.EnvironmentSetting>
    {
        public EnvironmentSetting(string name) { }
        public string Name { get { throw null; } set { } }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.EnvironmentSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.EnvironmentSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.EnvironmentSetting System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.EnvironmentSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.EnvironmentSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.EnvironmentSetting System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.EnvironmentSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.EnvironmentSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.EnvironmentSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ExitCodeMapping : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeMapping>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeMapping>
    {
        public ExitCodeMapping(int code, Azure.Compute.Batch.ExitOptions exitOptions) { }
        public int Code { get { throw null; } set { } }
        public Azure.Compute.Batch.ExitOptions ExitOptions { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ExitCodeMapping JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ExitCodeMapping PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ExitCodeMapping System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeMapping>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeMapping>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ExitCodeMapping System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeMapping>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeMapping>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeMapping>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ExitCodeRangeMapping : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeRangeMapping>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeRangeMapping>
    {
        public ExitCodeRangeMapping(int start, int end, Azure.Compute.Batch.ExitOptions exitOptions) { }
        public int End { get { throw null; } set { } }
        public Azure.Compute.Batch.ExitOptions ExitOptions { get { throw null; } set { } }
        public int Start { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ExitCodeRangeMapping JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ExitCodeRangeMapping PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ExitCodeRangeMapping System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeRangeMapping>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitCodeRangeMapping>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ExitCodeRangeMapping System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeRangeMapping>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeRangeMapping>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitCodeRangeMapping>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ExitConditions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitConditions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitConditions>
    {
        public ExitConditions() { }
        public Azure.Compute.Batch.ExitOptions DefaultExitOptions { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ExitCodeRangeMapping> ExitCodeRanges { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ExitCodeMapping> ExitCodes { get { throw null; } }
        public Azure.Compute.Batch.ExitOptions FileUploadError { get { throw null; } set { } }
        public Azure.Compute.Batch.ExitOptions PreProcessingError { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ExitConditions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ExitConditions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ExitConditions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitConditions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitConditions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ExitConditions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitConditions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitConditions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitConditions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ExitOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitOptions>
    {
        public ExitOptions() { }
        public Azure.Compute.Batch.DependencyAction? DependencyAction { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchJobActionKind? JobAction { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ExitOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ExitOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ExitOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ExitOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ExitOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ExitOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FileProperties : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.FileProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.FileProperties>
    {
        internal FileProperties() { }
        public long ContentLength { get { throw null; } }
        public string ContentType { get { throw null; } }
        public System.DateTimeOffset? CreationTime { get { throw null; } }
        public string FileMode { get { throw null; } }
        public System.DateTimeOffset LastModified { get { throw null; } }
        protected virtual Azure.Compute.Batch.FileProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.FileProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.FileProperties System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.FileProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.FileProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.FileProperties System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.FileProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.FileProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.FileProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HardwareProfile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HardwareProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HardwareProfile>
    {
        public HardwareProfile() { }
        public Azure.Compute.Batch.VirtualMachineSizeProperties VmSizeProperties { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.HardwareProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.HardwareProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.HardwareProfile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HardwareProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HardwareProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.HardwareProfile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HardwareProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HardwareProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HardwareProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HostEndpointSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HostEndpointSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HostEndpointSettings>
    {
        public HostEndpointSettings() { }
        public string InVmAccessControlProfileReferenceId { get { throw null; } set { } }
        public Azure.Compute.Batch.HostEndpointSettingsModeType? Mode { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.HostEndpointSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.HostEndpointSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.HostEndpointSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HostEndpointSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.HostEndpointSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.HostEndpointSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HostEndpointSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HostEndpointSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.HostEndpointSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct HostEndpointSettingsModeType : System.IEquatable<Azure.Compute.Batch.HostEndpointSettingsModeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public HostEndpointSettingsModeType(string value) { throw null; }
        public static Azure.Compute.Batch.HostEndpointSettingsModeType Audit { get { throw null; } }
        public static Azure.Compute.Batch.HostEndpointSettingsModeType Enforce { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.HostEndpointSettingsModeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.HostEndpointSettingsModeType left, Azure.Compute.Batch.HostEndpointSettingsModeType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.HostEndpointSettingsModeType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.HostEndpointSettingsModeType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.HostEndpointSettingsModeType left, Azure.Compute.Batch.HostEndpointSettingsModeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ImageVerificationType : System.IEquatable<Azure.Compute.Batch.ImageVerificationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ImageVerificationType(string value) { throw null; }
        public static Azure.Compute.Batch.ImageVerificationType Unverified { get { throw null; } }
        public static Azure.Compute.Batch.ImageVerificationType Verified { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ImageVerificationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ImageVerificationType left, Azure.Compute.Batch.ImageVerificationType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ImageVerificationType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ImageVerificationType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ImageVerificationType left, Azure.Compute.Batch.ImageVerificationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class InboundEndpoint : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InboundEndpoint>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InboundEndpoint>
    {
        internal InboundEndpoint() { }
        public int BackendPort { get { throw null; } }
        public int FrontendPort { get { throw null; } }
        public string Name { get { throw null; } }
        public Azure.Compute.Batch.InboundEndpointProtocol Protocol { get { throw null; } }
        public string PublicFqdn { get { throw null; } }
        public System.Net.IPAddress PublicIpAddress { get { throw null; } }
        protected virtual Azure.Compute.Batch.InboundEndpoint JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.InboundEndpoint PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.InboundEndpoint System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InboundEndpoint>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InboundEndpoint>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.InboundEndpoint System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InboundEndpoint>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InboundEndpoint>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InboundEndpoint>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct InboundEndpointProtocol : System.IEquatable<Azure.Compute.Batch.InboundEndpointProtocol>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public InboundEndpointProtocol(string value) { throw null; }
        public static Azure.Compute.Batch.InboundEndpointProtocol Tcp { get { throw null; } }
        public static Azure.Compute.Batch.InboundEndpointProtocol Udp { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.InboundEndpointProtocol other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.InboundEndpointProtocol left, Azure.Compute.Batch.InboundEndpointProtocol right) { throw null; }
        public static implicit operator Azure.Compute.Batch.InboundEndpointProtocol (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.InboundEndpointProtocol? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.InboundEndpointProtocol left, Azure.Compute.Batch.InboundEndpointProtocol right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class InstanceViewStatus : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InstanceViewStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InstanceViewStatus>
    {
        internal InstanceViewStatus() { }
        public string Code { get { throw null; } }
        public string DisplayStatus { get { throw null; } }
        public Azure.Compute.Batch.StatusLevelTypes? Level { get { throw null; } }
        public string Message { get { throw null; } }
        public System.DateTimeOffset? Time { get { throw null; } }
        protected virtual Azure.Compute.Batch.InstanceViewStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.InstanceViewStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.InstanceViewStatus System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InstanceViewStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.InstanceViewStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.InstanceViewStatus System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InstanceViewStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InstanceViewStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.InstanceViewStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct IpAddressProvisioningType : System.IEquatable<Azure.Compute.Batch.IpAddressProvisioningType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public IpAddressProvisioningType(string value) { throw null; }
        public static Azure.Compute.Batch.IpAddressProvisioningType BatchManaged { get { throw null; } }
        public static Azure.Compute.Batch.IpAddressProvisioningType NoPublicIpAddresses { get { throw null; } }
        public static Azure.Compute.Batch.IpAddressProvisioningType UserManaged { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.IpAddressProvisioningType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.IpAddressProvisioningType left, Azure.Compute.Batch.IpAddressProvisioningType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.IpAddressProvisioningType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.IpAddressProvisioningType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.IpAddressProvisioningType left, Azure.Compute.Batch.IpAddressProvisioningType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct IPFamily : System.IEquatable<Azure.Compute.Batch.IPFamily>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public IPFamily(string value) { throw null; }
        public static Azure.Compute.Batch.IPFamily IPv4 { get { throw null; } }
        public static Azure.Compute.Batch.IPFamily IPv6 { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.IPFamily other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.IPFamily left, Azure.Compute.Batch.IPFamily right) { throw null; }
        public static implicit operator Azure.Compute.Batch.IPFamily (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.IPFamily? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.IPFamily left, Azure.Compute.Batch.IPFamily right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class IPTag : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.IPTag>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.IPTag>
    {
        public IPTag() { }
        public string IpTagType { get { throw null; } set { } }
        public string Tag { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.IPTag JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.IPTag PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.IPTag System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.IPTag>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.IPTag>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.IPTag System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.IPTag>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.IPTag>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.IPTag>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class LinuxUserConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.LinuxUserConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.LinuxUserConfiguration>
    {
        public LinuxUserConfiguration() { }
        public int? Gid { get { throw null; } set { } }
        public string SshPrivateKey { get { throw null; } set { } }
        public int? Uid { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.LinuxUserConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.LinuxUserConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.LinuxUserConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.LinuxUserConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.LinuxUserConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.LinuxUserConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.LinuxUserConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.LinuxUserConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.LinuxUserConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LoginMode : System.IEquatable<Azure.Compute.Batch.LoginMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LoginMode(string value) { throw null; }
        public static Azure.Compute.Batch.LoginMode Batch { get { throw null; } }
        public static Azure.Compute.Batch.LoginMode Interactive { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.LoginMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.LoginMode left, Azure.Compute.Batch.LoginMode right) { throw null; }
        public static implicit operator Azure.Compute.Batch.LoginMode (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.LoginMode? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.LoginMode left, Azure.Compute.Batch.LoginMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagedDisk : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ManagedDisk>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ManagedDisk>
    {
        public ManagedDisk() { }
        public Azure.Compute.Batch.DiskEncryptionSetParameters DiskEncryptionSet { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchVmDiskSecurityProfile SecurityProfile { get { throw null; } set { } }
        public Azure.Compute.Batch.StorageAccountType? StorageAccountType { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ManagedDisk JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ManagedDisk PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ManagedDisk System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ManagedDisk>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ManagedDisk>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ManagedDisk System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ManagedDisk>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ManagedDisk>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ManagedDisk>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MaxInstancePercentPerZonePolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>
    {
        public MaxInstancePercentPerZonePolicy() { }
        public bool? Enabled { get { throw null; } set { } }
        public int Value { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.MaxInstancePercentPerZonePolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.MaxInstancePercentPerZonePolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.MaxInstancePercentPerZonePolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.MaxInstancePercentPerZonePolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MaxInstancePercentPerZonePolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MountConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MountConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MountConfiguration>
    {
        public MountConfiguration() { }
        public Azure.Compute.Batch.AzureBlobFileSystemConfiguration AzureBlobFileSystemConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.AzureFileShareConfiguration AzureFileShareConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.CifsMountConfiguration CifsMountConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.NfsMountConfiguration NfsMountConfiguration { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.MountConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.MountConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.MountConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MountConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MountConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.MountConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MountConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MountConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MountConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MultiInstanceSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MultiInstanceSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MultiInstanceSettings>
    {
        public MultiInstanceSettings(string coordinationCommandLine) { }
        public System.Collections.Generic.IList<Azure.Compute.Batch.ResourceFile> CommonResourceFiles { get { throw null; } }
        public string CoordinationCommandLine { get { throw null; } set { } }
        public int? NumberOfInstances { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.MultiInstanceSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.MultiInstanceSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.MultiInstanceSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MultiInstanceSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.MultiInstanceSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.MultiInstanceSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MultiInstanceSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MultiInstanceSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.MultiInstanceSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NetworkConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkConfiguration>
    {
        public NetworkConfiguration() { }
        public Azure.Compute.Batch.DynamicVNetAssignmentScope? DynamicVnetAssignmentScope { get { throw null; } set { } }
        public bool? EnableAcceleratedNetworking { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPoolEndpointConfiguration EndpointConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchPublicIpAddressConfiguration PublicIpAddressConfiguration { get { throw null; } set { } }
        public string SubnetId { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.NetworkConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.NetworkConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.NetworkConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.NetworkConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NetworkSecurityGroupRule : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkSecurityGroupRule>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkSecurityGroupRule>
    {
        public NetworkSecurityGroupRule(int priority, Azure.Compute.Batch.NetworkSecurityGroupRuleAccess access, string sourceAddressPrefix) { }
        public Azure.Compute.Batch.NetworkSecurityGroupRuleAccess Access { get { throw null; } set { } }
        public int Priority { get { throw null; } set { } }
        public string SourceAddressPrefix { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> SourcePortRanges { get { throw null; } }
        protected virtual Azure.Compute.Batch.NetworkSecurityGroupRule JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.NetworkSecurityGroupRule PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.NetworkSecurityGroupRule System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkSecurityGroupRule>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NetworkSecurityGroupRule>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.NetworkSecurityGroupRule System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkSecurityGroupRule>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkSecurityGroupRule>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NetworkSecurityGroupRule>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct NetworkSecurityGroupRuleAccess : System.IEquatable<Azure.Compute.Batch.NetworkSecurityGroupRuleAccess>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public NetworkSecurityGroupRuleAccess(string value) { throw null; }
        public static Azure.Compute.Batch.NetworkSecurityGroupRuleAccess Allow { get { throw null; } }
        public static Azure.Compute.Batch.NetworkSecurityGroupRuleAccess Deny { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.NetworkSecurityGroupRuleAccess other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.NetworkSecurityGroupRuleAccess left, Azure.Compute.Batch.NetworkSecurityGroupRuleAccess right) { throw null; }
        public static implicit operator Azure.Compute.Batch.NetworkSecurityGroupRuleAccess (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.NetworkSecurityGroupRuleAccess? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.NetworkSecurityGroupRuleAccess left, Azure.Compute.Batch.NetworkSecurityGroupRuleAccess right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class NfsMountConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NfsMountConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NfsMountConfiguration>
    {
        public NfsMountConfiguration(string source, string relativeMountPath) { }
        public string MountOptions { get { throw null; } set { } }
        public string RelativeMountPath { get { throw null; } set { } }
        public string Source { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.NfsMountConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.NfsMountConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.NfsMountConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NfsMountConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.NfsMountConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.NfsMountConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NfsMountConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NfsMountConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.NfsMountConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct OSType : System.IEquatable<Azure.Compute.Batch.OSType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public OSType(string value) { throw null; }
        public static Azure.Compute.Batch.OSType Linux { get { throw null; } }
        public static Azure.Compute.Batch.OSType Windows { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.OSType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.OSType left, Azure.Compute.Batch.OSType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.OSType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.OSType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.OSType left, Azure.Compute.Batch.OSType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class OutputFile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFile>
    {
        public OutputFile(string filePattern, Azure.Compute.Batch.OutputFileDestination destination, Azure.Compute.Batch.OutputFileUploadConfig uploadOptions) { }
        public Azure.Compute.Batch.OutputFileDestination Destination { get { throw null; } set { } }
        public string FilePattern { get { throw null; } set { } }
        public Azure.Compute.Batch.OutputFileUploadConfig UploadOptions { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.OutputFile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.OutputFile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.OutputFile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.OutputFile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class OutputFileBlobContainerDestination : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>
    {
        public OutputFileBlobContainerDestination(System.Uri containerUri) { }
        public System.Uri ContainerUri { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodeIdentityReference IdentityReference { get { throw null; } set { } }
        public string Path { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.OutputFileUploadHeader> UploadHeaders { get { throw null; } }
        protected virtual Azure.Compute.Batch.OutputFileBlobContainerDestination JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.OutputFileBlobContainerDestination PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.OutputFileBlobContainerDestination System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.OutputFileBlobContainerDestination System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileBlobContainerDestination>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class OutputFileDestination : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileDestination>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileDestination>
    {
        public OutputFileDestination() { }
        public Azure.Compute.Batch.OutputFileBlobContainerDestination Container { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.OutputFileDestination JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.OutputFileDestination PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.OutputFileDestination System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileDestination>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileDestination>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.OutputFileDestination System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileDestination>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileDestination>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileDestination>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct OutputFileUploadCondition : System.IEquatable<Azure.Compute.Batch.OutputFileUploadCondition>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public OutputFileUploadCondition(string value) { throw null; }
        public static Azure.Compute.Batch.OutputFileUploadCondition TaskCompletion { get { throw null; } }
        public static Azure.Compute.Batch.OutputFileUploadCondition TaskFailure { get { throw null; } }
        public static Azure.Compute.Batch.OutputFileUploadCondition TaskSuccess { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.OutputFileUploadCondition other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.OutputFileUploadCondition left, Azure.Compute.Batch.OutputFileUploadCondition right) { throw null; }
        public static implicit operator Azure.Compute.Batch.OutputFileUploadCondition (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.OutputFileUploadCondition? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.OutputFileUploadCondition left, Azure.Compute.Batch.OutputFileUploadCondition right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class OutputFileUploadConfig : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadConfig>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadConfig>
    {
        public OutputFileUploadConfig(Azure.Compute.Batch.OutputFileUploadCondition uploadCondition) { }
        public Azure.Compute.Batch.OutputFileUploadCondition UploadCondition { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.OutputFileUploadConfig JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.OutputFileUploadConfig PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.OutputFileUploadConfig System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadConfig>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadConfig>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.OutputFileUploadConfig System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadConfig>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadConfig>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadConfig>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class OutputFileUploadHeader : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadHeader>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadHeader>
    {
        public OutputFileUploadHeader(string name) { }
        public string Name { get { throw null; } set { } }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.OutputFileUploadHeader JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.OutputFileUploadHeader PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.OutputFileUploadHeader System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadHeader>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.OutputFileUploadHeader>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.OutputFileUploadHeader System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadHeader>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadHeader>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.OutputFileUploadHeader>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ParallelOperationsException : System.AggregateException
    {
        internal ParallelOperationsException() { }
        public override string ToString() { throw null; }
    }
    public partial class ProxyAgentSettings : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ProxyAgentSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ProxyAgentSettings>
    {
        public ProxyAgentSettings() { }
        public bool? Enabled { get { throw null; } set { } }
        public Azure.Compute.Batch.HostEndpointSettings Imds { get { throw null; } set { } }
        public Azure.Compute.Batch.HostEndpointSettings WireServer { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ProxyAgentSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ProxyAgentSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ProxyAgentSettings System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ProxyAgentSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ProxyAgentSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ProxyAgentSettings System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ProxyAgentSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ProxyAgentSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ProxyAgentSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RebootNodeOperation : Azure.Operation<Azure.Compute.Batch.BatchNode>
    {
        protected RebootNodeOperation() { }
        public RebootNodeOperation(Azure.Compute.Batch.BatchClient client, string operationId) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchNode Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RecentBatchJob : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RecentBatchJob>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RecentBatchJob>
    {
        internal RecentBatchJob() { }
        public string Id { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.Compute.Batch.RecentBatchJob JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.RecentBatchJob PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.RecentBatchJob System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RecentBatchJob>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RecentBatchJob>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.RecentBatchJob System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RecentBatchJob>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RecentBatchJob>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RecentBatchJob>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ReimageNodeOperation : Azure.Operation<Azure.Compute.Batch.BatchNode>
    {
        protected ReimageNodeOperation() { }
        public ReimageNodeOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchNode Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RemoveNodesOperation : Azure.Operation<Azure.Compute.Batch.BatchPool>
    {
        protected RemoveNodesOperation() { }
        public RemoveNodesOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchPool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RequestInformation
    {
        public RequestInformation() { }
        public Azure.Compute.Batch.BatchError BatchError { get { throw null; } protected internal set { } }
        public System.Guid? ClientRequestId { get { throw null; } protected internal set { } }
        public System.Net.HttpStatusCode? HttpStatusCode { get { throw null; } protected internal set { } }
        public string HttpStatusMessage { get { throw null; } protected internal set { } }
        public System.TimeSpan? RetryAfter { get { throw null; } protected internal set { } }
        public string ServiceRequestId { get { throw null; } protected internal set { } }
    }
    public partial class ResiliencyPolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResiliencyPolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResiliencyPolicy>
    {
        public ResiliencyPolicy() { }
        public Azure.Compute.Batch.ZoneAllocationPolicy ZoneAllocationPolicy { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ResiliencyPolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ResiliencyPolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ResiliencyPolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResiliencyPolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResiliencyPolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ResiliencyPolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResiliencyPolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResiliencyPolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResiliencyPolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResizeError : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResizeError>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResizeError>
    {
        internal ResizeError() { }
        public string Code { get { throw null; } }
        public string Message { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.BatchNameValuePair> Values { get { throw null; } }
        protected virtual Azure.Compute.Batch.ResizeError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ResizeError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ResizeError System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResizeError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResizeError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ResizeError System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResizeError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResizeError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResizeError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResizePoolOperation : Azure.Operation<Azure.Compute.Batch.BatchPool>
    {
        protected ResizePoolOperation() { }
        public ResizePoolOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchPool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ResourceFile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResourceFile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResourceFile>
    {
        public ResourceFile() { }
        public string AutoStorageContainerName { get { throw null; } set { } }
        public string BlobPrefix { get { throw null; } set { } }
        public string FileMode { get { throw null; } set { } }
        public string FilePath { get { throw null; } set { } }
        public System.Uri HttpUri { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodeIdentityReference IdentityReference { get { throw null; } set { } }
        public System.Uri StorageContainerUri { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ResourceFile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ResourceFile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ResourceFile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResourceFile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ResourceFile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ResourceFile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResourceFile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResourceFile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ResourceFile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RollingUpgradePolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RollingUpgradePolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RollingUpgradePolicy>
    {
        public RollingUpgradePolicy() { }
        public bool? IsCrossZoneUpgradeEnabled { get { throw null; } set { } }
        public int? MaxBatchInstancePercent { get { throw null; } set { } }
        public int? MaxUnhealthyInstancePercent { get { throw null; } set { } }
        public int? MaxUnhealthyUpgradedInstancePercent { get { throw null; } set { } }
        public System.TimeSpan? PauseTimeBetweenBatches { get { throw null; } set { } }
        public bool? PrioritizeUnhealthyInstances { get { throw null; } set { } }
        public bool? RollbackFailedInstancesOnPolicyBreach { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.RollingUpgradePolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.RollingUpgradePolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.RollingUpgradePolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RollingUpgradePolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.RollingUpgradePolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.RollingUpgradePolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RollingUpgradePolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RollingUpgradePolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.RollingUpgradePolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SchedulingState : System.IEquatable<Azure.Compute.Batch.SchedulingState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SchedulingState(string value) { throw null; }
        public static Azure.Compute.Batch.SchedulingState Disabled { get { throw null; } }
        public static Azure.Compute.Batch.SchedulingState Enabled { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.SchedulingState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.SchedulingState left, Azure.Compute.Batch.SchedulingState right) { throw null; }
        public static implicit operator Azure.Compute.Batch.SchedulingState (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.SchedulingState? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.SchedulingState left, Azure.Compute.Batch.SchedulingState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SecurityEncryptionTypes : System.IEquatable<Azure.Compute.Batch.SecurityEncryptionTypes>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SecurityEncryptionTypes(string value) { throw null; }
        public static Azure.Compute.Batch.SecurityEncryptionTypes DiskWithVMGuestState { get { throw null; } }
        public static Azure.Compute.Batch.SecurityEncryptionTypes NonPersistedTPM { get { throw null; } }
        public static Azure.Compute.Batch.SecurityEncryptionTypes VMGuestStateOnly { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.SecurityEncryptionTypes other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.SecurityEncryptionTypes left, Azure.Compute.Batch.SecurityEncryptionTypes right) { throw null; }
        public static implicit operator Azure.Compute.Batch.SecurityEncryptionTypes (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.SecurityEncryptionTypes? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.SecurityEncryptionTypes left, Azure.Compute.Batch.SecurityEncryptionTypes right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SecurityProfile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.SecurityProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.SecurityProfile>
    {
        public SecurityProfile() { }
        public bool? IsEncryptedAtHost { get { throw null; } set { } }
        public Azure.Compute.Batch.ProxyAgentSettings ProxyAgentSettings { get { throw null; } set { } }
        public Azure.Compute.Batch.SecurityTypes? SecurityType { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchUefiSettings UefiSettings { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.SecurityProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.SecurityProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.SecurityProfile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.SecurityProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.SecurityProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.SecurityProfile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.SecurityProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.SecurityProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.SecurityProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SecurityTypes : System.IEquatable<Azure.Compute.Batch.SecurityTypes>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SecurityTypes(string value) { throw null; }
        public static Azure.Compute.Batch.SecurityTypes ConfidentialVM { get { throw null; } }
        public static Azure.Compute.Batch.SecurityTypes TrustedLaunch { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.SecurityTypes other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.SecurityTypes left, Azure.Compute.Batch.SecurityTypes right) { throw null; }
        public static implicit operator Azure.Compute.Batch.SecurityTypes (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.SecurityTypes? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.SecurityTypes left, Azure.Compute.Batch.SecurityTypes right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ServiceArtifactReference : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ServiceArtifactReference>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ServiceArtifactReference>
    {
        public ServiceArtifactReference() { }
        public ServiceArtifactReference(string id) { }
        public string Id { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ServiceArtifactReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ServiceArtifactReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ServiceArtifactReference System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ServiceArtifactReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ServiceArtifactReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ServiceArtifactReference System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ServiceArtifactReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ServiceArtifactReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ServiceArtifactReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class StartNodeOperation : Azure.Operation<Azure.Compute.Batch.BatchNode>
    {
        protected StartNodeOperation() { }
        public StartNodeOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchNode Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct StatusLevelTypes : System.IEquatable<Azure.Compute.Batch.StatusLevelTypes>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public StatusLevelTypes(string value) { throw null; }
        public static Azure.Compute.Batch.StatusLevelTypes Error { get { throw null; } }
        public static Azure.Compute.Batch.StatusLevelTypes Info { get { throw null; } }
        public static Azure.Compute.Batch.StatusLevelTypes Warning { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.StatusLevelTypes other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.StatusLevelTypes left, Azure.Compute.Batch.StatusLevelTypes right) { throw null; }
        public static implicit operator Azure.Compute.Batch.StatusLevelTypes (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.StatusLevelTypes? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.StatusLevelTypes left, Azure.Compute.Batch.StatusLevelTypes right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class StopPoolResizeOperation : Azure.Operation<Azure.Compute.Batch.BatchPool>
    {
        protected StopPoolResizeOperation() { }
        public StopPoolResizeOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override Azure.Compute.Batch.BatchPool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct StorageAccountType : System.IEquatable<Azure.Compute.Batch.StorageAccountType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public StorageAccountType(string value) { throw null; }
        public static Azure.Compute.Batch.StorageAccountType PremiumLRS { get { throw null; } }
        public static Azure.Compute.Batch.StorageAccountType StandardLRS { get { throw null; } }
        public static Azure.Compute.Batch.StorageAccountType StandardSSDLRS { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.StorageAccountType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.StorageAccountType left, Azure.Compute.Batch.StorageAccountType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.StorageAccountType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.StorageAccountType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.StorageAccountType left, Azure.Compute.Batch.StorageAccountType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class TaskResultHandler
    {
        protected TaskResultHandler() { }
        public abstract Azure.Compute.Batch.CreateTaskResultStatus HandleTaskResult(Azure.Compute.Batch.CreateTaskResult taskResult, System.Threading.CancellationToken cancellationToken);
    }
    public partial class TerminateJobOperation : Azure.Operation<bool>
    {
        protected TerminateJobOperation() { }
        public TerminateJobOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override bool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class TerminateJobScheduleOperation : Azure.Operation<bool>
    {
        protected TerminateJobScheduleOperation() { }
        public TerminateJobScheduleOperation(Azure.Compute.Batch.BatchClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public override bool Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct UpgradeMode : System.IEquatable<Azure.Compute.Batch.UpgradeMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public UpgradeMode(string value) { throw null; }
        public static Azure.Compute.Batch.UpgradeMode Automatic { get { throw null; } }
        public static Azure.Compute.Batch.UpgradeMode Manual { get { throw null; } }
        public static Azure.Compute.Batch.UpgradeMode Rolling { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.UpgradeMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.UpgradeMode left, Azure.Compute.Batch.UpgradeMode right) { throw null; }
        public static implicit operator Azure.Compute.Batch.UpgradeMode (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.UpgradeMode? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.UpgradeMode left, Azure.Compute.Batch.UpgradeMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class UpgradePolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UpgradePolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UpgradePolicy>
    {
        public UpgradePolicy() { }
        public UpgradePolicy(Azure.Compute.Batch.UpgradeMode mode) { }
        public Azure.Compute.Batch.AutomaticOsUpgradePolicy AutomaticOsUpgradePolicy { get { throw null; } set { } }
        public Azure.Compute.Batch.UpgradeMode Mode { get { throw null; } set { } }
        public Azure.Compute.Batch.RollingUpgradePolicy RollingUpgradePolicy { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.UpgradePolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.UpgradePolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.UpgradePolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UpgradePolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UpgradePolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.UpgradePolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UpgradePolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UpgradePolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UpgradePolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UploadBatchServiceLogsOptions : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>
    {
        public UploadBatchServiceLogsOptions(System.Uri containerUri, System.DateTimeOffset startTime) { }
        public System.Uri ContainerUri { get { throw null; } }
        public System.DateTimeOffset? EndTime { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodeIdentityReference IdentityReference { get { throw null; } set { } }
        public System.DateTimeOffset StartTime { get { throw null; } }
        protected virtual Azure.Compute.Batch.UploadBatchServiceLogsOptions JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static implicit operator Azure.Core.RequestContent (Azure.Compute.Batch.UploadBatchServiceLogsOptions uploadBatchServiceLogsOptions) { throw null; }
        protected virtual Azure.Compute.Batch.UploadBatchServiceLogsOptions PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.UploadBatchServiceLogsOptions System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.UploadBatchServiceLogsOptions System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsOptions>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UploadBatchServiceLogsResult : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>
    {
        internal UploadBatchServiceLogsResult() { }
        public int NumberOfFilesUploaded { get { throw null; } }
        public string VirtualDirectoryName { get { throw null; } }
        protected virtual Azure.Compute.Batch.UploadBatchServiceLogsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Compute.Batch.UploadBatchServiceLogsResult (Azure.Response response) { throw null; }
        protected virtual Azure.Compute.Batch.UploadBatchServiceLogsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.UploadBatchServiceLogsResult System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.UploadBatchServiceLogsResult System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UploadBatchServiceLogsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UserAccount : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserAccount>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserAccount>
    {
        public UserAccount(string name, string password) { }
        public Azure.Compute.Batch.ElevationLevel? ElevationLevel { get { throw null; } set { } }
        public Azure.Compute.Batch.LinuxUserConfiguration LinuxUserConfiguration { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Password { get { throw null; } set { } }
        public Azure.Compute.Batch.WindowsUserConfiguration WindowsUserConfiguration { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.UserAccount JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.UserAccount PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.UserAccount System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserAccount>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserAccount>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.UserAccount System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserAccount>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserAccount>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserAccount>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UserIdentity : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserIdentity>
    {
        public UserIdentity() { }
        public Azure.Compute.Batch.AutoUserSpecification AutoUser { get { throw null; } set { } }
        public string Username { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.UserIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.UserIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.UserIdentity System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.UserIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.UserIdentity System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.UserIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VirtualMachineConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineConfiguration>
    {
        public VirtualMachineConfiguration() { }
        public VirtualMachineConfiguration(Azure.Compute.Batch.BatchVmImageReference imageReference, string nodeAgentSkuId) { }
        public Azure.Compute.Batch.BatchContainerConfiguration ContainerConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.DataDisk> DataDisks { get { throw null; } }
        public Azure.Compute.Batch.DiskEncryptionConfiguration DiskEncryptionConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.VMExtension> Extensions { get { throw null; } }
        public Azure.Compute.Batch.HardwareProfile HardwareProfile { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchVmImageReference ImageReference { get { throw null; } set { } }
        public string LicenseType { get { throw null; } set { } }
        public string NodeAgentSkuId { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchNodePlacementConfiguration NodePlacementConfiguration { get { throw null; } set { } }
        public Azure.Compute.Batch.BatchOsDisk OsDisk { get { throw null; } set { } }
        public Azure.Compute.Batch.ZonePlacement Placement { get { throw null; } set { } }
        public Azure.Compute.Batch.ResiliencyPolicy ResiliencyPolicy { get { throw null; } set { } }
        public Azure.Compute.Batch.SecurityProfile SecurityProfile { get { throw null; } set { } }
        public Azure.Compute.Batch.ServiceArtifactReference ServiceArtifactReference { get { throw null; } set { } }
        public Azure.Compute.Batch.WindowsConfiguration WindowsConfiguration { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.VirtualMachineConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VirtualMachineConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VirtualMachineConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VirtualMachineConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VirtualMachineInfo : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineInfo>
    {
        internal VirtualMachineInfo() { }
        public Azure.Compute.Batch.BatchVmImageReference ImageReference { get { throw null; } }
        public string ScaleSetVmResourceId { get { throw null; } }
        protected virtual Azure.Compute.Batch.VirtualMachineInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VirtualMachineInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VirtualMachineInfo System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VirtualMachineInfo System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VirtualMachineSizeProperties : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSizeProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSizeProperties>
    {
        public VirtualMachineSizeProperties() { }
        public int? VCpusAvailable { get { throw null; } set { } }
        public int? VCpusPerCore { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.VirtualMachineSizeProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VirtualMachineSizeProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VirtualMachineSizeProperties System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSizeProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSizeProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VirtualMachineSizeProperties System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSizeProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSizeProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSizeProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct VirtualMachineSkuAllocationStrategy : System.IEquatable<Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public VirtualMachineSkuAllocationStrategy(string value) { throw null; }
        public static Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy CapacityOptimized { get { throw null; } }
        public static Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy LowestPrice { get { throw null; } }
        public static Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy Prioritized { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy left, Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy right) { throw null; }
        public static implicit operator Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy left, Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class VirtualMachineSkuProfile : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfile>
    {
        public VirtualMachineSkuProfile() { }
        public Azure.Compute.Batch.VirtualMachineSkuAllocationStrategy? AllocationStrategy { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize> VmSizes { get { throw null; } }
        protected virtual Azure.Compute.Batch.VirtualMachineSkuProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VirtualMachineSkuProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VirtualMachineSkuProfile System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VirtualMachineSkuProfile System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VirtualMachineSkuProfileVmSize : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>
    {
        public VirtualMachineSkuProfileVmSize(string name) { }
        public string Name { get { throw null; } set { } }
        public int? Rank { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.VirtualMachineSkuProfileVmSize JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VirtualMachineSkuProfileVmSize PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VirtualMachineSkuProfileVmSize System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VirtualMachineSkuProfileVmSize System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VirtualMachineSkuProfileVmSize>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VMExtension : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtension>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtension>
    {
        public VMExtension(string name, string publisher, string type) { }
        public bool? IsAutomaticUpgradeEnabled { get { throw null; } set { } }
        public bool? IsMinorVersionAutoUpgradeEnabled { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> ProtectedSettings { get { throw null; } }
        public System.Collections.Generic.IList<string> ProvisionAfterExtensions { get { throw null; } }
        public string Publisher { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Settings { get { throw null; } }
        public string Type { get { throw null; } set { } }
        public string TypeHandlerVersion { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.VMExtension JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VMExtension PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VMExtension System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtension>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtension>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VMExtension System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtension>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtension>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtension>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VMExtensionInstanceView : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtensionInstanceView>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtensionInstanceView>
    {
        internal VMExtensionInstanceView() { }
        public string Name { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.InstanceViewStatus> Statuses { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Compute.Batch.InstanceViewStatus> SubStatuses { get { throw null; } }
        protected virtual Azure.Compute.Batch.VMExtensionInstanceView JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.VMExtensionInstanceView PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.VMExtensionInstanceView System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtensionInstanceView>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.VMExtensionInstanceView>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.VMExtensionInstanceView System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtensionInstanceView>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtensionInstanceView>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.VMExtensionInstanceView>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WindowsConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsConfiguration>
    {
        public WindowsConfiguration() { }
        public bool? EnableAutomaticUpdates { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.WindowsConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.WindowsConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.WindowsConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.WindowsConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WindowsUserConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsUserConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsUserConfiguration>
    {
        public WindowsUserConfiguration() { }
        public Azure.Compute.Batch.LoginMode? LoginMode { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.WindowsUserConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.WindowsUserConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.WindowsUserConfiguration System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsUserConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.WindowsUserConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.WindowsUserConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsUserConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsUserConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.WindowsUserConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZoneAllocationPolicy : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZoneAllocationPolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZoneAllocationPolicy>
    {
        public ZoneAllocationPolicy() { }
        public Azure.Compute.Batch.MaxInstancePercentPerZonePolicy MaxInstancePercentPerZonePolicy { get { throw null; } set { } }
        public int? MaxZoneCount { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ZoneAllocationPolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ZoneAllocationPolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ZoneAllocationPolicy System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZoneAllocationPolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZoneAllocationPolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ZoneAllocationPolicy System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZoneAllocationPolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZoneAllocationPolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZoneAllocationPolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZonePlacement : System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZonePlacement>, System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZonePlacement>
    {
        public ZonePlacement() { }
        public Azure.Compute.Batch.ZonePlacementPolicyType ZonePlacementPolicy { get { throw null; } set { } }
        protected virtual Azure.Compute.Batch.ZonePlacement JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Compute.Batch.ZonePlacement PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Compute.Batch.ZonePlacement System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZonePlacement>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Compute.Batch.ZonePlacement>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Compute.Batch.ZonePlacement System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZonePlacement>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZonePlacement>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Compute.Batch.ZonePlacement>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ZonePlacementPolicyType : System.IEquatable<Azure.Compute.Batch.ZonePlacementPolicyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ZonePlacementPolicyType(string value) { throw null; }
        public static Azure.Compute.Batch.ZonePlacementPolicyType Auto { get { throw null; } }
        public bool Equals(Azure.Compute.Batch.ZonePlacementPolicyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Compute.Batch.ZonePlacementPolicyType left, Azure.Compute.Batch.ZonePlacementPolicyType right) { throw null; }
        public static implicit operator Azure.Compute.Batch.ZonePlacementPolicyType (string value) { throw null; }
        public static implicit operator Azure.Compute.Batch.ZonePlacementPolicyType? (string value) { throw null; }
        public static bool operator !=(Azure.Compute.Batch.ZonePlacementPolicyType left, Azure.Compute.Batch.ZonePlacementPolicyType right) { throw null; }
        public override string ToString() { throw null; }
    }
}
namespace Microsoft.Extensions.Azure
{
    public static partial class ComputeBatchClientBuilderExtensions
    {
        public static Azure.Core.Extensions.IAzureClientBuilder<Azure.Compute.Batch.BatchClient, Azure.Compute.Batch.BatchClientOptions> AddBatchClient<TBuilder>(this TBuilder builder, System.Uri endpoint) where TBuilder : Azure.Core.Extensions.IAzureClientFactoryBuilderWithCredential { throw null; }
        public static Azure.Core.Extensions.IAzureClientBuilder<Azure.Compute.Batch.BatchClient, Azure.Compute.Batch.BatchClientOptions> AddBatchClient<TBuilder>(this TBuilder builder, System.Uri endpoint, Azure.AzureNamedKeyCredential credential) where TBuilder : Azure.Core.Extensions.IAzureClientFactoryBuilder { throw null; }
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute("Requires unreferenced code until we opt into EnableConfigurationBindingGenerator.")]
        public static Azure.Core.Extensions.IAzureClientBuilder<Azure.Compute.Batch.BatchClient, Azure.Compute.Batch.BatchClientOptions> AddBatchClient<TBuilder, TConfiguration>(this TBuilder builder, TConfiguration configuration) where TBuilder : Azure.Core.Extensions.IAzureClientFactoryBuilderWithConfiguration<TConfiguration> { throw null; }
    }
}

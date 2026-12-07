namespace Azure.Template.Contoso
{
    public partial class AzureTemplateContosoContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureTemplateContosoContext() { }
        public static Azure.Template.Contoso.AzureTemplateContosoContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class ContosoModelFactory
    {
        public static Azure.Template.Contoso.FakedSharedModel FakedSharedModel(string tag = null, System.DateTimeOffset createdOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.Template.Contoso.MaintenanceEvent MaintenanceEvent(string eventId = null, System.DateTimeOffset startedOn = default(System.DateTimeOffset), System.DateTimeOffset? endedOn = default(System.DateTimeOffset?), string status = null) { throw null; }
        public static Azure.Template.Contoso.MaintenanceWindow MaintenanceWindow(string dayOfWeek = null, string startTime = null, int durationInMinutes = 0) { throw null; }
        public static Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError ResourceOperationStatusWidgetSuiteWidgetSuiteError(string id = null, Azure.Template.Contoso.OperationState status = default(Azure.Template.Contoso.OperationState), Azure.ResponseError error = null, Azure.Template.Contoso.WidgetSuite result = null) { throw null; }
        public static Azure.Template.Contoso.WidgetSuite WidgetSuite(string name = null, string manufacturerId = null, Azure.Template.Contoso.FakedSharedModel sharedModel = null, Azure.Template.Contoso.MaintenanceWindow maintenanceWindow = null) { throw null; }
    }
    public partial class ContosoWidgets
    {
        protected ContosoWidgets() { }
        public virtual Azure.Core.Pipeline.HttpPipeline Pipeline { get { throw null; } }
        public virtual Azure.Operation<System.BinaryData> CreateOrUpdateWidget(Azure.WaitUntil waitUntil, string widgetName, Azure.Core.RequestContent content, Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Operation<System.BinaryData>> CreateOrUpdateWidgetAsync(Azure.WaitUntil waitUntil, string widgetName, Azure.Core.RequestContent content, Azure.RequestContext context = null) { throw null; }
        public virtual Azure.Operation<System.BinaryData> DeleteWidget(Azure.WaitUntil waitUntil, string widgetName, Azure.RequestContext context) { throw null; }
        public virtual Azure.Operation<Azure.Template.Contoso.WidgetSuite> DeleteWidget(Azure.WaitUntil waitUntil, string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Operation<System.BinaryData>> DeleteWidgetAsync(Azure.WaitUntil waitUntil, string widgetName, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Operation<Azure.Template.Contoso.WidgetSuite>> DeleteWidgetAsync(Azure.WaitUntil waitUntil, string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetMaintenanceEvent(string widgetName, string eventId, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Template.Contoso.MaintenanceEvent> GetMaintenanceEvent(string widgetName, string eventId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetMaintenanceEventAsync(string widgetName, string eventId, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Template.Contoso.MaintenanceEvent>> GetMaintenanceEventAsync(string widgetName, string eventId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetMaintenanceEvents(string widgetName, Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Template.Contoso.MaintenanceEvent> GetMaintenanceEvents(string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetMaintenanceEventsAsync(string widgetName, Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Template.Contoso.MaintenanceEvent> GetMaintenanceEventsAsync(string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetWidget(string widgetName, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Template.Contoso.WidgetSuite> GetWidget(string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetWidgetAsync(string widgetName, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Template.Contoso.WidgetSuite>> GetWidgetAsync(string widgetName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetWidgetOperationStatus(string widgetName, string operationId, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError> GetWidgetOperationStatus(string widgetName, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetWidgetOperationStatusAsync(string widgetName, string operationId, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>> GetWidgetOperationStatusAsync(string widgetName, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<System.BinaryData> GetWidgets(Azure.RequestContext context) { throw null; }
        public virtual Azure.Pageable<Azure.Template.Contoso.WidgetSuite> GetWidgets(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<System.BinaryData> GetWidgetsAsync(Azure.RequestContext context) { throw null; }
        public virtual Azure.AsyncPageable<Azure.Template.Contoso.WidgetSuite> GetWidgetsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class FakedSharedModel : System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.FakedSharedModel>, System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.FakedSharedModel>
    {
        public FakedSharedModel() { }
        public System.DateTimeOffset CreatedOn { get { throw null; } set { } }
        public string Tag { get { throw null; } set { } }
        protected virtual Azure.Template.Contoso.FakedSharedModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Template.Contoso.FakedSharedModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Template.Contoso.FakedSharedModel System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.FakedSharedModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.FakedSharedModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Template.Contoso.FakedSharedModel System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.FakedSharedModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.FakedSharedModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.FakedSharedModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MaintenanceEvent : System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceEvent>, System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceEvent>
    {
        internal MaintenanceEvent() { }
        public System.DateTimeOffset? EndedOn { get { throw null; } }
        public string EventId { get { throw null; } }
        public System.DateTimeOffset StartedOn { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.Template.Contoso.MaintenanceEvent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Template.Contoso.MaintenanceEvent (Azure.Response response) { throw null; }
        protected virtual Azure.Template.Contoso.MaintenanceEvent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Template.Contoso.MaintenanceEvent System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceEvent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceEvent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Template.Contoso.MaintenanceEvent System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceEvent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceEvent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceEvent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MaintenanceWindow : System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceWindow>, System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceWindow>
    {
        public MaintenanceWindow() { }
        public string DayOfWeek { get { throw null; } set { } }
        public int DurationInMinutes { get { throw null; } set { } }
        public string StartTime { get { throw null; } set { } }
        protected virtual Azure.Template.Contoso.MaintenanceWindow JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.Template.Contoso.MaintenanceWindow PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Template.Contoso.MaintenanceWindow System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceWindow>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.MaintenanceWindow>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Template.Contoso.MaintenanceWindow System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceWindow>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceWindow>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.MaintenanceWindow>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct OperationState : System.IEquatable<Azure.Template.Contoso.OperationState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public OperationState(string value) { throw null; }
        public static Azure.Template.Contoso.OperationState Canceled { get { throw null; } }
        public static Azure.Template.Contoso.OperationState Failed { get { throw null; } }
        public static Azure.Template.Contoso.OperationState NotStarted { get { throw null; } }
        public static Azure.Template.Contoso.OperationState Running { get { throw null; } }
        public static Azure.Template.Contoso.OperationState Succeeded { get { throw null; } }
        public bool Equals(Azure.Template.Contoso.OperationState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Template.Contoso.OperationState left, Azure.Template.Contoso.OperationState right) { throw null; }
        public static implicit operator Azure.Template.Contoso.OperationState (string value) { throw null; }
        public static implicit operator Azure.Template.Contoso.OperationState? (string value) { throw null; }
        public static bool operator !=(Azure.Template.Contoso.OperationState left, Azure.Template.Contoso.OperationState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResourceOperationStatusWidgetSuiteWidgetSuiteError : System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>, System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>
    {
        internal ResourceOperationStatusWidgetSuiteWidgetSuiteError() { }
        public Azure.ResponseError Error { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.Template.Contoso.WidgetSuite Result { get { throw null; } }
        public Azure.Template.Contoso.OperationState Status { get { throw null; } }
        protected virtual Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError (Azure.Response response) { throw null; }
        protected virtual Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.ResourceOperationStatusWidgetSuiteWidgetSuiteError>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WidgetManagerClient
    {
        protected WidgetManagerClient() { }
        [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
        public WidgetManagerClient(Azure.Template.Contoso.WidgetManagerClientSettings settings) { }
        public WidgetManagerClient(System.Uri endpoint, Azure.Core.TokenCredential credential) { }
        public WidgetManagerClient(System.Uri endpoint, Azure.Core.TokenCredential credential, Azure.Template.Contoso.WidgetManagerClientOptions options) { }
        public virtual Azure.Core.Pipeline.HttpPipeline Pipeline { get { throw null; } }
        public virtual Azure.Template.Contoso.ContosoWidgets GetContosoWidgetsClient() { throw null; }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public static partial class WidgetManagerClientHostExtensions
    {
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedWidgetManagerClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedWidgetManagerClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName, System.Action<Azure.Template.Contoso.WidgetManagerClientSettings> configureSettings) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddWidgetManagerClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddWidgetManagerClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName, System.Action<Azure.Template.Contoso.WidgetManagerClientSettings> configureSettings) { throw null; }
    }
    public partial class WidgetManagerClientOptions : Azure.Core.ClientOptions
    {
        public WidgetManagerClientOptions(Azure.Template.Contoso.WidgetManagerClientOptions.ServiceVersion version = Azure.Template.Contoso.WidgetManagerClientOptions.ServiceVersion.V2027_03_01_Preview) { }
        public enum ServiceVersion
        {
            V2022_11_01_Preview = 1,
            V2022_12_01 = 2,
            V2027_03_01_Preview = 3,
        }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public partial class WidgetManagerClientSettings : System.ClientModel.Primitives.ClientSettings
    {
        public WidgetManagerClientSettings() { }
        public System.Uri Endpoint { get { throw null; } set { } }
        public Azure.Template.Contoso.WidgetManagerClientOptions Options { get { throw null; } set { } }
        protected override void BindCore(Microsoft.Extensions.Configuration.IConfigurationSection section) { }
    }
    public partial class WidgetSuite : System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.WidgetSuite>, System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.WidgetSuite>
    {
        public WidgetSuite() { }
        public Azure.Template.Contoso.MaintenanceWindow MaintenanceWindow { get { throw null; } set { } }
        public string ManufacturerId { get { throw null; } set { } }
        public string Name { get { throw null; } }
        public Azure.Template.Contoso.FakedSharedModel SharedModel { get { throw null; } set { } }
        protected virtual Azure.Template.Contoso.WidgetSuite JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        public static explicit operator Azure.Template.Contoso.WidgetSuite (Azure.Response response) { throw null; }
        protected virtual Azure.Template.Contoso.WidgetSuite PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.Template.Contoso.WidgetSuite System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.WidgetSuite>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.Template.Contoso.WidgetSuite>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.Template.Contoso.WidgetSuite System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.WidgetSuite>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.WidgetSuite>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.Template.Contoso.WidgetSuite>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

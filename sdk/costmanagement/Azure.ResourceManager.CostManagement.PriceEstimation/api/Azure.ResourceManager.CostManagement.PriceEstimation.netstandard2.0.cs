namespace Azure.ResourceManager.CostManagement.PriceEstimation
{
    public partial class AzureResourceManagerCostManagementPriceEstimationContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerCostManagementPriceEstimationContext() { }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.AzureResourceManagerCostManagementPriceEstimationContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class CostManagementPriceEstimationExtensions
    {
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult> EstimatePrices(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.WaitUntil waitUntil, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>> EstimatePricesAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.WaitUntil waitUntil, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult> GetEstimatePricesOperationResult(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>> GetEstimatePricesOperationResultAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.CostManagement.PriceEstimation.Mocking
{
    public partial class MockableCostManagementPriceEstimationSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableCostManagementPriceEstimationSubscriptionResource() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult> EstimatePrices(Azure.WaitUntil waitUntil, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>> EstimatePricesAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult> GetEstimatePricesOperationResult(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>> GetEstimatePricesOperationResultAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.CostManagement.PriceEstimation.Models
{
    public static partial class ArmCostManagementPriceEstimationModelFactory
    {
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary EstimateCostSummary(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus status = default(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus), double? amount = default(double?), double? knownAmount = default(double?)) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue PriceEstimateAppliedValue(string field = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue value = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue PriceEstimateArrayValue(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue> items = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue PriceEstimateBooleanValue(bool isTrue = false) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult PriceEstimateComponentResult(string component = null, System.Collections.Generic.IEnumerable<string> meterIds = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary monthly = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary upfront = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent PriceEstimateContent(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput> resources = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic PriceEstimateDiagnostic(string code = null, string message = null, string target = null, string component = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration PriceEstimateEffectiveConfiguration(Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), string resourceApiVersion = null, System.Collections.Generic.IEnumerable<string> defaultedFields = null, System.Collections.Generic.IEnumerable<string> assumedUsageFields = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue> appliedValues = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue PriceEstimateNamedValue(string name = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue value = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue PriceEstimateNumberValue(double value = 0) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue PriceEstimateObjectValue(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> members = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput PriceEstimateResourceInput(Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), string resourceApiVersion = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> inputs = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult PriceEstimateResourceResult(int inputIndex = 0, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration configuration = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary monthly = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary upfront = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult> components = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> issues = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> assumptions = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult PriceEstimateResult(string currency = null, System.DateTimeOffset pricingEffectiveOn = default(System.DateTimeOffset), System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult> results = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals totals = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> assumptions = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue PriceEstimateStringValue(string value = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals PriceEstimateTotals(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary monthly = null, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary upfront = null) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PriceEstimateValue(string kind = null) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EstimateCostStatus : System.IEquatable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EstimateCostStatus(string value) { throw null; }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus Complete { get { throw null; } }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus Partial { get { throw null; } }
        public static Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus Unavailable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus left, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus left, Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class EstimateCostSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>
    {
        internal EstimateCostSummary() { }
        public double? Amount { get { throw null; } }
        public double? KnownAmount { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostStatus Status { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateAppliedValue : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>
    {
        internal PriceEstimateAppliedValue() { }
        public string Field { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue Value { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateArrayValue : Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>
    {
        public PriceEstimateArrayValue(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue> items) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue> Items { get { throw null; } }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateArrayValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateBooleanValue : Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>
    {
        public PriceEstimateBooleanValue(bool isTrue) { }
        public bool IsTrue { get { throw null; } set { } }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateBooleanValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateComponentResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>
    {
        internal PriceEstimateComponentResult() { }
        public string Component { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> MeterIds { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Monthly { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Upfront { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>
    {
        public PriceEstimateContent(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput> resources) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput> Resources { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateDiagnostic : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>
    {
        internal PriceEstimateDiagnostic() { }
        public string Code { get { throw null; } }
        public string Component { get { throw null; } }
        public string Message { get { throw null; } }
        public string Target { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateEffectiveConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>
    {
        internal PriceEstimateEffectiveConfiguration() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateAppliedValue> AppliedValues { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> AssumedUsageFields { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> DefaultedFields { get { throw null; } }
        public string ResourceApiVersion { get { throw null; } }
        public Azure.Core.ResourceType ResourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateNamedValue : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>
    {
        public PriceEstimateNamedValue(string name, Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue value) { }
        public string Name { get { throw null; } set { } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue Value { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateNumberValue : Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>
    {
        public PriceEstimateNumberValue(double value) { }
        public double Value { get { throw null; } set { } }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNumberValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateObjectValue : Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>
    {
        public PriceEstimateObjectValue(System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> members) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> Members { get { throw null; } }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateObjectValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateResourceInput : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>
    {
        public PriceEstimateResourceInput(Azure.Core.ResourceType resourceType, string resourceApiVersion, System.Collections.Generic.IEnumerable<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> inputs) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateNamedValue> Inputs { get { throw null; } }
        public string ResourceApiVersion { get { throw null; } }
        public Azure.Core.ResourceType ResourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceInput>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateResourceResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>
    {
        internal PriceEstimateResourceResult() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> Assumptions { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateComponentResult> Components { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateEffectiveConfiguration Configuration { get { throw null; } }
        public int InputIndex { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> Issues { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Monthly { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Upfront { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>
    {
        internal PriceEstimateResult() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateDiagnostic> Assumptions { get { throw null; } }
        public string Coverage { get { throw null; } }
        public string Currency { get { throw null; } }
        public System.DateTimeOffset PricingEffectiveOn { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResourceResult> Results { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals Totals { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateStringValue : Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>
    {
        public PriceEstimateStringValue(string value) { }
        public string Value { get { throw null; } set { } }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateStringValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PriceEstimateTotals : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>
    {
        internal PriceEstimateTotals() { }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Monthly { get { throw null; } }
        public Azure.ResourceManager.CostManagement.PriceEstimation.Models.EstimateCostSummary Upfront { get { throw null; } }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateTotals>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class PriceEstimateValue : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>
    {
        internal PriceEstimateValue() { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.CostManagement.PriceEstimation.Models.PriceEstimateValue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

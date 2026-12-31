namespace Azure.Security.CodeTransparency
{
    public enum AuthorizedReceiptBehavior
    {
        VerifyAnyMatching = 0,
        VerifyAllMatching = 1,
        RequireAll = 2,
    }
    public partial class AzureSecurityCodeTransparencyContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        public AzureSecurityCodeTransparencyContext() { }
    }
    public static partial class CcfReceipt
    {
        public static int CcfProofLeafLabel { get { throw null; } }
        public static int CcfProofPathLabel { get { throw null; } }
        public static int CcfTreeAlgLabel { get { throw null; } }
        public static int CoseHeaderEmbeddedReceipts { get { throw null; } }
        public static int CosePhdrVdpLabel { get { throw null; } }
        public static int CosePhdrVdsLabel { get { throw null; } }
        public static int CoseReceiptCwtIssLabel { get { throw null; } }
        public static int CoseReceiptCwtMapLabel { get { throw null; } }
        public static int CoseReceiptInclusionProofLabel { get { throw null; } }
        public static ulong ReceiptHeaderIssuer { get { throw null; } }
        public static ulong ReceiptHeaderKeyId { get { throw null; } }
        public static string ReceiptHeaderRegistrationTime { get { throw null; } }
        public static string ReceiptHeaderServiceId { get { throw null; } }
        public static string ReceiptHeaderTreeAlgorithm { get { throw null; } }
        public static string SupportedTreeAlgorithm { get { throw null; } }
        public static string GetRegistrationTransactionId(byte[] receiptCoseSign1Bytes) { throw null; }
    }
    public partial class CcfReceiptVerifier
    {
        public CcfReceiptVerifier() { }
        public static void Verify(byte[] receiptCoseSign1Bytes, byte[] signedStatementCoseSign1Bytes, Azure.Security.CodeTransparency.CodeTransparencyVerificationKey verificationKey) { }
        public static void Verify(byte[] receiptCoseSign1Bytes, byte[] signedStatementCoseSign1Bytes, Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet verificationKeys) { }
        public static void Verify(byte[] receiptCoseSign1Bytes, byte[] signedStatementCoseSign1Bytes, string keyId, System.Security.Cryptography.ECDsa publicKey) { }
    }
    public partial class CodeTransparencyCertificateClient
    {
        protected CodeTransparencyCertificateClient() { }
        public CodeTransparencyCertificateClient(System.Uri endpoint) { }
        public CodeTransparencyCertificateClient(System.Uri endpoint, Azure.Security.CodeTransparency.CodeTransparencyClientOptions options) { }
        public virtual Azure.Response GetServiceIdentity(string ledgerId, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Security.CodeTransparency.ServiceIdentityResult> GetServiceIdentity(string ledgerId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetServiceIdentityAsync(string ledgerId, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Security.CodeTransparency.ServiceIdentityResult>> GetServiceIdentityAsync(string ledgerId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class CodeTransparencyClient
    {
        protected CodeTransparencyClient() { }
        [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
        public CodeTransparencyClient(Azure.Security.CodeTransparency.CodeTransparencyClientSettings settings) { }
        public CodeTransparencyClient(System.Uri endpoint) { }
        public CodeTransparencyClient(System.Uri endpoint, Azure.AzureKeyCredential credential) { }
        public CodeTransparencyClient(System.Uri endpoint, Azure.AzureKeyCredential credential, Azure.Security.CodeTransparency.CodeTransparencyClientOptions options) { }
        public CodeTransparencyClient(System.Uri endpoint, Azure.Security.CodeTransparency.CodeTransparencyClientOptions options) { }
        public virtual Azure.Core.Pipeline.HttpPipeline Pipeline { get { throw null; } }
        public virtual Azure.Response CreateEntry(Azure.Core.RequestContent content, bool? waitForCommit = default(bool?), Azure.RequestContext context = null) { throw null; }
        public virtual Azure.NullableResponse<System.BinaryData> CreateEntry(System.BinaryData body, bool? waitForCommit = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> CreateEntryAsync(Azure.Core.RequestContent content, bool? waitForCommit = default(bool?), Azure.RequestContext context = null) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<System.BinaryData>> CreateEntryAsync(System.BinaryData body, bool? waitForCommit = default(bool?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetEntry(string entryId, Azure.RequestContext context) { throw null; }
        public virtual Azure.NullableResponse<System.BinaryData> GetEntry(string entryId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetEntryAsync(string entryId, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<System.BinaryData>> GetEntryAsync(string entryId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static string GetEntryIdFromLocation(Azure.Response response) { throw null; }
        public virtual Azure.Response GetEntryStatement(string entryId, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<System.BinaryData> GetEntryStatement(string entryId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetEntryStatementAsync(string entryId, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<System.BinaryData>> GetEntryStatementAsync(string entryId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetPublicKeys(Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet> GetPublicKeys(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetPublicKeysAsync(Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet>> GetPublicKeysAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetScittKey(string kid, Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKey> GetScittKey(string kid, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetScittKeyAsync(string kid, Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKey>> GetScittKeyAsync(string kid, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetScittKeys(Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet> GetScittKeys(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetScittKeysAsync(Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet>> GetScittKeysAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response GetTransparencyConfigCbor(Azure.RequestContext context) { throw null; }
        public virtual Azure.Response<System.BinaryData> GetTransparencyConfigCbor(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response> GetTransparencyConfigCborAsync(Azure.RequestContext context) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<System.BinaryData>> GetTransparencyConfigCborAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual void RunTransparentStatementVerification(byte[] signedStatementCoseSign1Bytes, byte[] receiptCoseSign1Bytes) { }
        public static void VerifyTransparentStatement(byte[] transparentStatementCoseSign1Bytes, Azure.Security.CodeTransparency.CodeTransparencyVerificationOptions verificationOptions = null, Azure.Security.CodeTransparency.CodeTransparencyClientOptions clientOptions = null) { }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public static partial class CodeTransparencyClientHostExtensions
    {
        public static System.ClientModel.Primitives.IClientBuilder AddCodeTransparencyClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddCodeTransparencyClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string sectionName, System.Action<Azure.Security.CodeTransparency.CodeTransparencyClientSettings> configureSettings) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCodeTransparencyClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName) { throw null; }
        public static System.ClientModel.Primitives.IClientBuilder AddKeyedCodeTransparencyClient(this Microsoft.Extensions.Hosting.IHostApplicationBuilder host, string key, string sectionName, System.Action<Azure.Security.CodeTransparency.CodeTransparencyClientSettings> configureSettings) { throw null; }
    }
    public partial class CodeTransparencyClientOptions : Azure.Core.ClientOptions
    {
        public CodeTransparencyClientOptions(Azure.Security.CodeTransparency.CodeTransparencyClientOptions.ServiceVersion version = Azure.Security.CodeTransparency.CodeTransparencyClientOptions.ServiceVersion.V2026_03_26) { }
        public System.TimeSpan CacheTimeToLive { get { throw null; } set { } }
        public System.Uri IdentityClientEndpoint { get { throw null; } set { } }
        public virtual Azure.Security.CodeTransparency.CodeTransparencyCertificateClient CreateCertificateClient() { throw null; }
        public enum ServiceVersion
        {
            V2026_03_26 = 1,
        }
    }
    [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("SCME0002")]
    public partial class CodeTransparencyClientSettings : System.ClientModel.Primitives.ClientSettings
    {
        public CodeTransparencyClientSettings() { }
        public System.Uri Endpoint { get { throw null; } set { } }
        public Azure.Security.CodeTransparency.CodeTransparencyClientOptions Options { get { throw null; } set { } }
        protected override void BindCore(Microsoft.Extensions.Configuration.IConfigurationSection section) { }
    }
    public sealed partial class CodeTransparencyDestination
    {
        internal CodeTransparencyDestination() { }
        public System.Uri Endpoint { get { throw null; } }
        public bool IsWriter { get { throw null; } }
        public string LedgerName { get { throw null; } }
        public static Azure.Security.CodeTransparency.CodeTransparencyDestination Read(System.Uri endpoint) { throw null; }
        public static Azure.Security.CodeTransparency.CodeTransparencyDestination ReadWrite(System.Uri endpoint) { throw null; }
    }
    public sealed partial class CodeTransparencyEntryReference
    {
        public CodeTransparencyEntryReference(string ledgerName, string entryId) { }
        public string EntryId { get { throw null; } }
        public string LedgerName { get { throw null; } }
        public static Azure.Security.CodeTransparency.CodeTransparencyEntryReference Parse(string value) { throw null; }
        public override string ToString() { throw null; }
    }
    public enum CodeTransparencyKeyResolutionMode
    {
        TrustStoreThenNetwork = 0,
        TrustStoreOnly = 1,
    }
    public static partial class CodeTransparencyModelFactory
    {
        public static Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult CodeTransparencyRegistrationResult(Azure.Security.CodeTransparency.CodeTransparencyEntryReference reference, System.BinaryData receipt, System.Collections.Generic.IEnumerable<string> uncertainAttempts = null) { throw null; }
        public static Azure.Security.CodeTransparency.ServiceIdentityResult ServiceIdentityResult(string ledgerTlsCertificate) { throw null; }
    }
    public sealed partial class CodeTransparencyRegistrationException : Azure.RequestFailedException
    {
        public CodeTransparencyRegistrationException(Azure.RequestFailedException failure, Azure.Security.CodeTransparency.CodeTransparencyRegistrationOutcome outcome, Azure.Security.CodeTransparency.CodeTransparencyRegistrationPhase phase, Azure.Security.CodeTransparency.CodeTransparencyEntryReference reference = null, string ledgerName = null, string entryId = null, System.Collections.Generic.IEnumerable<string> uncertainAttempts = null) : base (default(string)) { }
        public string EntryId { get { throw null; } }
        public string LedgerName { get { throw null; } }
        public Azure.Security.CodeTransparency.CodeTransparencyRegistrationOutcome Outcome { get { throw null; } }
        public Azure.Security.CodeTransparency.CodeTransparencyRegistrationPhase Phase { get { throw null; } }
        public Azure.Security.CodeTransparency.CodeTransparencyEntryReference Reference { get { throw null; } }
        public Azure.Response ServiceResponse { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> UncertainAttempts { get { throw null; } }
    }
    public partial class CodeTransparencyRegistrationOperation : Azure.Operation<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult>
    {
        protected CodeTransparencyRegistrationOperation() { }
        public CodeTransparencyRegistrationOperation(Azure.Security.CodeTransparency.CodeTransparencySetClient client, string id) { }
        public override bool HasCompleted { get { throw null; } }
        public override bool HasValue { get { throw null; } }
        public override string Id { get { throw null; } }
        public virtual Azure.Security.CodeTransparency.CodeTransparencyEntryReference Reference { get { throw null; } }
        public virtual System.Collections.Generic.IReadOnlyList<string> UncertainAttempts { get { throw null; } }
        public override Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult Value { get { throw null; } }
        public override Azure.Response GetRawResponse() { throw null; }
        public override Azure.Response UpdateStatus(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> UpdateStatusAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult> WaitForCompletion(Azure.Core.DelayStrategy delayStrategy, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult> WaitForCompletion(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult> WaitForCompletion(System.TimeSpan pollingInterval, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult>> WaitForCompletionAsync(Azure.Core.DelayStrategy delayStrategy, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult>> WaitForCompletionAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response<Azure.Security.CodeTransparency.CodeTransparencyRegistrationResult>> WaitForCompletionAsync(System.TimeSpan pollingInterval, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response WaitForCompletionResponse(Azure.Core.DelayStrategy delayStrategy, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response WaitForCompletionResponse(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override Azure.Response WaitForCompletionResponse(System.TimeSpan pollingInterval, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public override System.Threading.Tasks.ValueTask<Azure.Response> WaitForCompletionResponseAsync(Azure.Core.DelayStrategy delayStrategy, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public enum CodeTransparencyRegistrationOutcome
    {
        NotSubmitted = 0,
        Rejected = 1,
        Uncertain = 2,
        Accepted = 3,
        Invalidated = 4,
    }
    public enum CodeTransparencyRegistrationPhase
    {
        Select = 0,
        Identity = 1,
        Authenticate = 2,
        Submit = 3,
        Poll = 4,
    }
    public sealed partial class CodeTransparencyRegistrationResult
    {
        internal CodeTransparencyRegistrationResult() { }
        public System.BinaryData Receipt { get { throw null; } }
        public Azure.Security.CodeTransparency.CodeTransparencyEntryReference Reference { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> UncertainAttempts { get { throw null; } }
    }
    public partial class CodeTransparencySetClient : System.IDisposable
    {
        protected CodeTransparencySetClient() { }
        public CodeTransparencySetClient(System.Collections.Generic.IEnumerable<Azure.Security.CodeTransparency.CodeTransparencyDestination> destinations) { }
        public CodeTransparencySetClient(System.Collections.Generic.IEnumerable<Azure.Security.CodeTransparency.CodeTransparencyDestination> destinations, Azure.AzureKeyCredential credential) { }
        public CodeTransparencySetClient(System.Collections.Generic.IEnumerable<Azure.Security.CodeTransparency.CodeTransparencyDestination> destinations, Azure.AzureKeyCredential credential, Azure.Security.CodeTransparency.CodeTransparencySetClientOptions options) { }
        public CodeTransparencySetClient(System.Collections.Generic.IEnumerable<Azure.Security.CodeTransparency.CodeTransparencyDestination> destinations, Azure.Security.CodeTransparency.CodeTransparencySetClientOptions options) { }
        public virtual Azure.Security.CodeTransparency.CodeTransparencyRegistrationOperation CreateEntry(Azure.WaitUntil waitUntil, System.BinaryData signedStatement, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Security.CodeTransparency.CodeTransparencyRegistrationOperation> CreateEntryAsync(Azure.WaitUntil waitUntil, System.BinaryData signedStatement, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Security.CodeTransparency.CodeTransparencyRegistrationOperation CreateEntryOnLedger(Azure.WaitUntil waitUntil, string ledgerName, System.BinaryData signedStatement, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Security.CodeTransparency.CodeTransparencyRegistrationOperation> CreateEntryOnLedgerAsync(Azure.WaitUntil waitUntil, string ledgerName, System.BinaryData signedStatement, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public void Dispose() { }
        protected virtual void Dispose(bool disposing) { }
        public virtual Azure.Response<System.BinaryData> GetEntryStatement(Azure.Security.CodeTransparency.CodeTransparencyEntryReference reference, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<System.BinaryData>> GetEntryStatementAsync(Azure.Security.CodeTransparency.CodeTransparencyEntryReference reference, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Security.CodeTransparency.CodeTransparencyClient GetLedgerClient(string ledgerName) { throw null; }
    }
    public sealed partial class CodeTransparencySetClientOptions
    {
        public CodeTransparencySetClientOptions(Azure.Security.CodeTransparency.CodeTransparencySetClientOptions.ServiceVersion version = Azure.Security.CodeTransparency.CodeTransparencySetClientOptions.ServiceVersion.V2026_03_26) { }
        public System.TimeSpan AttemptTimeout { get { throw null; } set { } }
        public Azure.Core.DiagnosticsOptions Diagnostics { get { throw null; } }
        public System.TimeSpan FailedLedgerSkipDuration { get { throw null; } set { } }
        public bool IsAmbiguousWriteRetryEnabled { get { throw null; } set { } }
        public int MaxAdditionalPasses { get { throw null; } set { } }
        public System.TimeSpan MaxRetryDelay { get { throw null; } set { } }
        public System.TimeSpan OperationTimeout { get { throw null; } set { } }
        public System.TimeSpan RetryDelay { get { throw null; } set { } }
        public Azure.Core.RetryMode RetryMode { get { throw null; } set { } }
        public Azure.Security.CodeTransparency.CodeTransparencyWriteStrategy WriteStrategy { get { throw null; } set { } }
        public enum ServiceVersion
        {
            V2026_03_26 = 1,
        }
    }
    public sealed partial class CodeTransparencyTrustStore
    {
        public CodeTransparencyTrustStore() { }
        public System.Collections.Generic.IReadOnlyDictionary<string, Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet> KeysByIssuer { get { throw null; } }
        public static Azure.Security.CodeTransparency.CodeTransparencyTrustStore FromBinaryData(System.BinaryData data) { throw null; }
        public bool RemoveKeys(string issuerDomain) { throw null; }
        public void SetKeys(string issuerDomain, Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet keys) { }
        public System.BinaryData ToBinaryData() { throw null; }
        public bool TryGetKeys(string issuerDomain, out Azure.Security.CodeTransparency.CodeTransparencyVerificationKeySet keys) { throw null; }
    }
    public sealed partial class CodeTransparencyVerificationKey
    {
        public CodeTransparencyVerificationKey(string keyId, System.Security.Cryptography.ECDsa publicKey) { }
        public string KeyId { get { throw null; } }
        public System.Security.Cryptography.ECDsa ToECDsa() { throw null; }
    }
    public sealed partial class CodeTransparencyVerificationKeySet
    {
        public CodeTransparencyVerificationKeySet(System.Collections.Generic.IEnumerable<Azure.Security.CodeTransparency.CodeTransparencyVerificationKey> keys) { }
        public System.Collections.Generic.IReadOnlyList<Azure.Security.CodeTransparency.CodeTransparencyVerificationKey> Keys { get { throw null; } }
        public bool TryGetKey(string keyId, out Azure.Security.CodeTransparency.CodeTransparencyVerificationKey key) { throw null; }
    }
    public sealed partial class CodeTransparencyVerificationOptions
    {
        public CodeTransparencyVerificationOptions() { }
        public System.Collections.Generic.IList<string> AuthorizedDomains { get { throw null; } }
        public Azure.Security.CodeTransparency.AuthorizedReceiptBehavior AuthorizedReceiptBehavior { get { throw null; } set { } }
        public Azure.Security.CodeTransparency.CodeTransparencyKeyResolutionMode KeyResolutionMode { get { throw null; } set { } }
        public Azure.Security.CodeTransparency.CodeTransparencyTrustStore TrustStore { get { throw null; } set { } }
        public Azure.Security.CodeTransparency.UnauthorizedReceiptBehavior UnauthorizedReceiptBehavior { get { throw null; } set { } }
    }
    public enum CodeTransparencyWriteStrategy
    {
        RoundRobin = 0,
        Ordered = 1,
    }
    public partial class ServiceIdentityResult
    {
        internal ServiceIdentityResult() { }
        public System.DateTimeOffset CreatedOn { get { throw null; } }
        public string TlsCertificatePem { get { throw null; } }
        public System.Security.Cryptography.X509Certificates.X509Certificate2 GetCertificate() { throw null; }
    }
    public enum UnauthorizedReceiptBehavior
    {
        VerifyAll = 0,
        IgnoreAll = 1,
        FailIfPresent = 2,
    }
}

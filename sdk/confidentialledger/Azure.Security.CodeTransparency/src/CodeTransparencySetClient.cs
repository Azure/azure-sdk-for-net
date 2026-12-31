// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Routes signed statements among up to ten independent Code Transparency ledgers. </summary>
    /// <remarks>
    /// Include only destinations permitted for the same signing policy and data. Keep the client alive until
    /// child calls and operations finish. Cancellation does not undo a registration. When available,
    /// the <see cref="OperationCanceledException"/>'s <see cref="Exception.InnerException"/> contains a <see cref="CodeTransparencyRegistrationException"/>.
    /// </remarks>
    public class CodeTransparencySetClient : IDisposable
    {
        private readonly LedgerSet<CodeTransparencyClient> _set;

        /// <summary> Initializes a client for mocking. </summary>
        protected CodeTransparencySetClient() { }

#pragma warning disable AZC0007 // A coordinator cannot expose ClientOptions transport and policy injection without compromising pinning and replay control.
        /// <summary> Creates a client for ledgers that explicitly allow registration without a bearer token. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        public CodeTransparencySetClient(IEnumerable<CodeTransparencyDestination> destinations)
            : this(destinations, (CodeTransparencySetClientOptions)null) { }

        /// <summary> Creates a client for ledgers that explicitly allow registration without a bearer token. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="options"> Options to snapshot for this client. </param>
        public CodeTransparencySetClient(IEnumerable<CodeTransparencyDestination> destinations, CodeTransparencySetClientOptions options)
        {
            _set = CreateSet(destinations, null, options);
        }

        /// <summary> Creates a client using a bearer token. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="credential"> A JWT credential for all members. The caller must update it before expiry. </param>
        public CodeTransparencySetClient(IEnumerable<CodeTransparencyDestination> destinations, AzureKeyCredential credential)
            : this(destinations, credential, null) { }

        /// <summary> Creates a client using a bearer token. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="credential"> A JWT credential for all members. The caller must update it before expiry. </param>
        /// <param name="options"> Options to snapshot for this client. </param>
        public CodeTransparencySetClient(IEnumerable<CodeTransparencyDestination> destinations, AzureKeyCredential credential, CodeTransparencySetClientOptions options)
        {
            Argument.AssertNotNull(credential, nameof(credential));
            _set = CreateSet(destinations, credential, options);
        }
#pragma warning restore AZC0007

        private static LedgerSet<CodeTransparencyClient> CreateSet(IEnumerable<CodeTransparencyDestination> destinations, AzureKeyCredential credential,
            CodeTransparencySetClientOptions options)
        {
            Argument.AssertNotNull(destinations, nameof(destinations));
            var snapshot = (options ?? new CodeTransparencySetClientOptions()).Settings.Snapshot();
            var identityClient = new CodeTransparencyCertificateClient(new LedgerPipelineOptions(snapshot.Diagnostics) { Retry = { MaxRetries = 0 } });
            return new LedgerSet<CodeTransparencyClient>(
                destinations.Select(d => d == null ? throw new ArgumentException("A ledger cannot be null.", nameof(destinations)) : (d.Endpoint, d.IsWriter)),
                snapshot, Connect,
                connection => new CodeTransparencyClient(connection),
                (write, cause) => new CodeTransparencyRegistrationException(write, cause), ReadError);

            LedgerConnection Connect(Uri endpoint, LedgerSetOptions settings)
            {
                var native = new LedgerPipelineOptions(settings.Diagnostics);
                CodeTransparencyClient.ApplyRetryDefaults(native);
                var identity = settings.TestTransport == null
                    ? new LedgerIdentity(LedgerEndpoint.GetName(endpoint), settings, LookupAsync,
                        (cert, pin) => CodeTransparencyClient.IsChainRootedIn(cert, pin, static () => DateTime.Now),
                        new CodeTransparencyClientOptions().CacheTimeToLive)
                    : null;
                return new LedgerConnection(endpoint, settings, identity,
                    credential == null ? null : _ => CodeTransparencyClient.CreateJwtPolicy(credential),
                    nativeRedirects: new CodeTransparencyRedirectPolicy(endpoint), options: native);
            }

            ValueTask<Response> LookupAsync(string name, bool async, CancellationToken cancellationToken)
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                return async ? new ValueTask<Response>(identityClient.GetServiceIdentityAsync(name, context))
                    : new ValueTask<Response>(identityClient.GetServiceIdentity(name, context));
            }
        }

        private static string ReadError(Response response)
        {
            if (response.Headers.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) == true)
            {
                return LedgerWrite.ReadJsonError(response);
            }
            try
            {
                // Different integer encodings can denote the same title key even in strict mode.
                var reader = new CborReader(response.Content.ToMemory(), CborConformanceMode.Strict);
                reader.ReadStartMap();
                string title = null;
                while (reader.PeekState() != CborReaderState.EndMap)
                {
                    if (reader.PeekState() != CborReaderState.NegativeInteger)
                    {
                        reader.SkipValue();
                    }
                    else if (reader.ReadInt64() == -1)
                    {
                        if (title != null)
                        {
                            return null;
                        }
                        title = reader.ReadTextString();
                        continue;
                    }
                    reader.SkipValue();
                }
                reader.ReadEndMap();
                return reader.BytesRemaining == 0 ? title : null;
            }
            catch (Exception e) when (e is CborContentException || e is InvalidOperationException || e is OverflowException)
            {
                // An undecodable error is never evidence of transaction invalidation.
                return null;
            }
        }

        /// <summary> Gets the existing client for a listed ledger with mandatory TLS verification. </summary>
        /// <remarks>
        /// Direct registrations can be retried even when <c>ClientOptions.Default.Retry.MaxRetries</c> is zero.
        /// Use <see cref="CreateEntryOnLedger"/> for the set's retry safeguards.
        /// </remarks>
        /// <param name="ledgerName"> The ledger name, including a historical ledger if listed. </param>
        public virtual CodeTransparencyClient GetLedgerClient(string ledgerName) => _set.Get(ledgerName).Client;

        /// <summary> Retrieves a transparent statement only from the original ledger. </summary>
        /// <param name="reference"> The saved entry reference. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual Response<BinaryData> GetEntryStatement(CodeTransparencyEntryReference reference, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(reference, nameof(reference));
            return _set.Get(reference.LedgerName, nameof(reference)).Client.GetEntryStatement(reference.EntryId, cancellationToken);
        }

        /// <inheritdoc cref="GetEntryStatement"/>
        public virtual Task<Response<BinaryData>> GetEntryStatementAsync(CodeTransparencyEntryReference reference, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(reference, nameof(reference));
            return _set.Get(reference.LedgerName, nameof(reference)).Client.GetEntryStatementAsync(reference.EntryId, cancellationToken);
        }

        /// <summary> Registers one signed statement with an eligible writer. </summary>
        /// <remarks> To require a specific ledger, use <see cref="CreateEntryOnLedger"/>. </remarks>
        /// <param name="waitUntil"> Return on local acceptance or wait for the receipt. </param>
        /// <param name="signedStatement"> The COSE_Sign1 envelope, submitted unchanged. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        /// <exception cref="CodeTransparencyRegistrationException"> Submission or completion failed. Inspect the outcome before retrying. </exception>
        public virtual CodeTransparencyRegistrationOperation CreateEntry(WaitUntil waitUntil, BinaryData signedStatement, CancellationToken cancellationToken = default) =>
            RegisterAsync(false, waitUntil, null, signedStatement, cancellationToken).EnsureCompleted();

        /// <inheritdoc cref="CreateEntry(WaitUntil, BinaryData, CancellationToken)"/>
        public virtual Task<CodeTransparencyRegistrationOperation> CreateEntryAsync(WaitUntil waitUntil, BinaryData signedStatement, CancellationToken cancellationToken = default) =>
            RegisterAsync(true, waitUntil, null, signedStatement, cancellationToken);

        /// <summary> Registers only with the named ledger, even if excluded from automatic selection. </summary>
        /// <param name="waitUntil"> Return on local acceptance or wait for the receipt. </param>
        /// <param name="ledgerName"> The required name of the destination. No other ledger is tried. </param>
        /// <param name="signedStatement"> The COSE_Sign1 envelope, submitted unchanged. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        /// <exception cref="CodeTransparencyRegistrationException"> Submission or completion failed. Inspect the outcome before retrying. </exception>
        public virtual CodeTransparencyRegistrationOperation CreateEntryOnLedger(WaitUntil waitUntil, string ledgerName, BinaryData signedStatement,
            CancellationToken cancellationToken = default) =>
            RegisterAsync(false, waitUntil, ledgerName ?? throw new ArgumentNullException(nameof(ledgerName)), signedStatement, cancellationToken).EnsureCompleted();

        /// <inheritdoc cref="CreateEntryOnLedger"/>
        public virtual Task<CodeTransparencyRegistrationOperation> CreateEntryOnLedgerAsync(WaitUntil waitUntil, string ledgerName, BinaryData signedStatement,
            CancellationToken cancellationToken = default) =>
            RegisterAsync(true, waitUntil, ledgerName ?? throw new ArgumentNullException(nameof(ledgerName)), signedStatement, cancellationToken);

        private async Task<CodeTransparencyRegistrationOperation> RegisterAsync(bool async, WaitUntil waitUntil, string ledgerName,
            BinaryData signedStatement, CancellationToken cancellationToken)
        {
            Argument.AssertNotNull(signedStatement, nameof(signedStatement));
            if (signedStatement.ToMemory().IsEmpty)
            {
                throw new ArgumentException("A signed statement is required.", nameof(signedStatement));
            }
            if (waitUntil != WaitUntil.Started && waitUntil != WaitUntil.Completed)
            {
                throw new ArgumentOutOfRangeException(nameof(waitUntil));
            }
            using var scope = _set.Diagnostics.CreateScope(ledgerName == null
                ? "CodeTransparencySetClient.CreateEntry"
                : "CodeTransparencySetClient.CreateEntryOnLedger");
            scope.Start();
            try
            {
                using var budget = new LedgerBudget(_set.Options, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                byte[] payload = signedStatement.ToArray();
                LedgerWrite write = await _set.SubmitAsync(async, ledgerName, null,
                    client => client.CreateCreateEntryRequest(RequestContent.Create(payload), null, null), budget).ConfigureAwait(false);
                var operation = new CodeTransparencyRegistrationOperation(_set, write, cancellationToken);
                if (waitUntil == WaitUntil.Completed)
                {
                    await operation.WaitAsync(async, budget).ConfigureAwait(false);
                }
                return operation;
            }
            catch (Exception e)
            {
                scope.Failed(e.GetType().Name);
                throw;
            }
        }

        internal LedgerSet<CodeTransparencyClient> Set => _set;

        /// <summary> Releases the connections owned by this client. Finish all child calls and waits first. </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary> Releases the client's resources, not the caller's credential. </summary>
        /// <param name="disposing"> Whether to release managed resources. </param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _set?.Dispose();
            }
        }
    }
}

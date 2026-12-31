// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Security.ConfidentialLedger.Certificate;
using Azure.Security.ConfidentialLedger.Models;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> Routes independent appends among up to ten customer-managed ledgers. Ledgers do not replicate one another. </summary>
    /// <remarks>
    /// Use a separate client for each set of permitted destinations. Keep the client alive until its operations
    /// and child calls finish. Cancellation stops waiting, not a submitted transaction. When available,
    /// the <see cref="OperationCanceledException"/>'s <see cref="Exception.InnerException"/> contains a <see cref="ConfidentialLedgerWriteException"/>.
    /// The set and its child clients request initial Microsoft Entra tokens without Continuous Access Evaluation (CAE).
    /// Coordinated submissions and polls do not replay authentication challenges.
    /// </remarks>
    public class ConfidentialLedgerSetClient : IDisposable
    {
        private readonly LedgerSet<ConfidentialLedgerClient> _set;

        /// <summary> Initializes a client for mocking. </summary>
        protected ConfidentialLedgerSetClient() { }

#pragma warning disable AZC0007 // A coordinator cannot expose ClientOptions transport and policy injection without compromising pinning and replay control.
        /// <summary> Creates a client for a set of ledgers using Microsoft Entra authentication. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="credential"> The credential to use on all ledgers. </param>
        public ConfidentialLedgerSetClient(IEnumerable<ConfidentialLedgerDestination> destinations, TokenCredential credential)
            : this(destinations, credential, null) { }

        /// <summary> Creates a client for a set of ledgers using Microsoft Entra authentication. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="credential"> The credential to use on all ledgers. </param>
        /// <param name="options"> Options to snapshot for this client. </param>
        public ConfidentialLedgerSetClient(IEnumerable<ConfidentialLedgerDestination> destinations, TokenCredential credential, ConfidentialLedgerSetClientOptions options)
            : this(destinations, credential ?? throw new ArgumentNullException(nameof(credential)), null, options) { }

        /// <summary> Creates a client using mutual TLS. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="clientCertificate"> The caller-owned certificate, which must remain valid for this client's lifetime. </param>
        public ConfidentialLedgerSetClient(IEnumerable<ConfidentialLedgerDestination> destinations, X509Certificate2 clientCertificate)
            : this(destinations, clientCertificate, null) { }

        /// <summary> Creates a client using mutual TLS. </summary>
        /// <param name="destinations"> The ordered ledger list. </param>
        /// <param name="clientCertificate"> The caller-owned certificate, which must remain valid for this client's lifetime. </param>
        /// <param name="options"> Options to snapshot for this client. </param>
        public ConfidentialLedgerSetClient(IEnumerable<ConfidentialLedgerDestination> destinations, X509Certificate2 clientCertificate, ConfidentialLedgerSetClientOptions options)
            : this(destinations, null, clientCertificate ?? throw new ArgumentNullException(nameof(clientCertificate)), options) { }
#pragma warning restore AZC0007

        private ConfidentialLedgerSetClient(IEnumerable<ConfidentialLedgerDestination> destinations, TokenCredential credential,
            X509Certificate2 clientCertificate, ConfidentialLedgerSetClientOptions options)
        {
            Argument.AssertNotNull(destinations, nameof(destinations));
            if (clientCertificate != null && !clientCertificate.HasPrivateKey)
            {
                throw new ArgumentException("The client certificate must have a private key.", nameof(clientCertificate));
            }
            var snapshot = (options ?? new ConfidentialLedgerSetClientOptions()).Settings.Snapshot();
            var identityClient = new ConfidentialLedgerCertificateClient(new LedgerPipelineOptions(snapshot.Diagnostics) { Retry = { MaxRetries = 0 } });
            _set = new LedgerSet<ConfidentialLedgerClient>(
                destinations.Select(d => d == null ? throw new ArgumentException("A ledger cannot be null.", nameof(destinations)) : (d.Endpoint, d.IsWriter)),
                snapshot, Connect,
                connection => new ConfidentialLedgerClient(connection),
                (write, cause) => new ConfidentialLedgerWriteException(write, cause), LedgerWrite.ReadJsonError);

            LedgerConnection Connect(Uri endpoint, LedgerSetOptions settings)
            {
                var identity = settings.TestTransport == null
                    ? new LedgerIdentity(LedgerEndpoint.GetName(endpoint), settings, LookupAsync, ConfidentialLedgerCertificateTrustStore.IsChainRootedIn)
                    : null;
                return new LedgerConnection(endpoint, settings, identity, credential == null ? null :
                    transport => new ConfidentialLedgerClient.SetAuthenticationPolicy(credential, transport), clientCertificate);
            }

            ValueTask<Response> LookupAsync(string name, bool async, CancellationToken cancellationToken)
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                return async ? new ValueTask<Response>(identityClient.GetLedgerIdentityAsync(name, context))
                    : new ValueTask<Response>(identityClient.GetLedgerIdentity(name, context));
            }
        }

        /// <summary> Gets the existing client for a listed ledger, with TLS verification enabled and read failover disabled. </summary>
        /// <remarks>
        /// Direct writes can be retried even when <c>ClientOptions.Default.Retry.MaxRetries</c> is zero.
        /// Use <see cref="PostEntryToLedger"/> for the set's retry safeguards.
        /// </remarks>
        /// <param name="ledgerName"> The ledger name, including a historical ledger if listed. </param>
        public virtual ConfidentialLedgerClient GetLedgerClient(string ledgerName) => _set.Get(ledgerName).Client;

        /// <summary> Retrieves an entry only from its original ledger and collection. </summary>
        /// <param name="reference"> The saved entry reference. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual Response<LedgerQueryResult> GetLedgerEntry(ConfidentialLedgerEntryReference reference, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(reference, nameof(reference));
            return _set.Get(reference.LedgerName, nameof(reference)).Client
                .GetLedgerEntry(reference.TransactionId, reference.CollectionId, cancellationToken);
        }

        /// <inheritdoc cref="GetLedgerEntry"/>
        public virtual Task<Response<LedgerQueryResult>> GetLedgerEntryAsync(ConfidentialLedgerEntryReference reference, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(reference, nameof(reference));
            return _set.Get(reference.LedgerName, nameof(reference)).Client
                .GetLedgerEntryAsync(reference.TransactionId, reference.CollectionId, cancellationToken);
        }

        /// <summary> Appends one independent entry to an eligible writer. </summary>
        /// <remarks> To require a specific ledger, use <see cref="PostEntryToLedger"/>. </remarks>
        /// <param name="waitUntil"> Return on local acceptance or wait for global commitment. </param>
        /// <param name="entry"> The entry, without user-defined function hooks. </param>
        /// <param name="collectionId"> The collection, or null for the default. </param>
        /// <param name="tags"> Comma-separated tags. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        /// <exception cref="ConfidentialLedgerWriteException"> Submission or completion failed. Inspect the outcome before retrying. </exception>
        public virtual ConfidentialLedgerWriteOperation PostLedgerEntry(WaitUntil waitUntil, LedgerEntry entry, string collectionId = null,
            string tags = null, CancellationToken cancellationToken = default) =>
            PostAsync(false, waitUntil, null, entry, collectionId, tags, cancellationToken).EnsureCompleted();

        /// <inheritdoc cref="PostLedgerEntry(WaitUntil, LedgerEntry, string, string, CancellationToken)"/>
        public virtual Task<ConfidentialLedgerWriteOperation> PostLedgerEntryAsync(WaitUntil waitUntil, LedgerEntry entry, string collectionId = null,
            string tags = null, CancellationToken cancellationToken = default) =>
            PostAsync(true, waitUntil, null, entry, collectionId, tags, cancellationToken);

        /// <summary> Appends only to the named ledger, even when it is excluded from automatic writes. </summary>
        /// <param name="waitUntil"> Return on local acceptance or wait for global commitment. </param>
        /// <param name="ledgerName"> The required name of the destination. No other ledger is tried. </param>
        /// <param name="entry"> The entry, without user-defined function hooks. </param>
        /// <param name="collectionId"> The collection, or null for the default. </param>
        /// <param name="tags"> Comma-separated tags. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        /// <exception cref="ConfidentialLedgerWriteException"> Submission or completion failed. Inspect the outcome before retrying. </exception>
        public virtual ConfidentialLedgerWriteOperation PostEntryToLedger(WaitUntil waitUntil, string ledgerName, LedgerEntry entry,
            string collectionId = null, string tags = null, CancellationToken cancellationToken = default) =>
            PostAsync(false, waitUntil, ledgerName ?? throw new ArgumentNullException(nameof(ledgerName)), entry, collectionId, tags, cancellationToken).EnsureCompleted();

        /// <inheritdoc cref="PostEntryToLedger"/>
        public virtual Task<ConfidentialLedgerWriteOperation> PostEntryToLedgerAsync(WaitUntil waitUntil, string ledgerName, LedgerEntry entry,
            string collectionId = null, string tags = null, CancellationToken cancellationToken = default) =>
            PostAsync(true, waitUntil, ledgerName ?? throw new ArgumentNullException(nameof(ledgerName)), entry, collectionId, tags, cancellationToken);

        private async Task<ConfidentialLedgerWriteOperation> PostAsync(bool async, WaitUntil waitUntil, string ledgerName,
            LedgerEntry entry, string collectionId, string tags, CancellationToken cancellationToken)
        {
            Argument.AssertNotNull(entry, nameof(entry));
            Argument.AssertNotNullOrEmpty(entry.Contents, nameof(entry));
            if (entry.PreHooks.Count != 0 || entry.PostHooks.Count != 0)
            {
                throw new ArgumentException("Use a single-ledger client for writes with hooks.", nameof(entry));
            }
            if (waitUntil != WaitUntil.Started && waitUntil != WaitUntil.Completed)
            {
                throw new ArgumentOutOfRangeException(nameof(waitUntil));
            }
            using var scope = _set.Diagnostics.CreateScope(ledgerName == null
                ? "ConfidentialLedgerSetClient.PostLedgerEntry"
                : "ConfidentialLedgerSetClient.PostEntryToLedger");
            scope.Start();
            try
            {
                using var budget = new LedgerBudget(_set.Options, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                using var buffer = new MemoryStream();
                using RequestContent content = entry;
                content.WriteTo(buffer, cancellationToken);
                byte[] payload = buffer.ToArray();
                LedgerWrite write = await _set.SubmitAsync(async, ledgerName, collectionId,
                    client => client.CreateCreateLedgerEntryRequest(RequestContent.Create(payload), collectionId, tags, null), budget).ConfigureAwait(false);
                var operation = new ConfidentialLedgerWriteOperation(_set, write, cancellationToken);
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

        internal LedgerSet<ConfidentialLedgerClient> Set => _set;

        /// <summary> Releases the connections owned by this client. Finish all child calls and waits first. </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary> Releases resources owned by this client, not the caller's credential or certificate. </summary>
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

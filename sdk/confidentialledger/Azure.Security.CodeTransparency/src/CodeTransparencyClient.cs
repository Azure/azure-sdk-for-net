// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Security.Cryptography.Cose;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Security.Ledger;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Security.CodeTransparency
{
    [CodeGenSuppress("CreateGetTransparencyConfigCborRequest", typeof(RequestContext))]
    [CodeGenSuppress("GetScittKeys", typeof(RequestContext))]
    [CodeGenSuppress("GetScittKeysAsync", typeof(RequestContext))]
    [CodeGenSuppress("GetScittKey", typeof(string), typeof(RequestContext))]
    [CodeGenSuppress("GetScittKeyAsync", typeof(string), typeof(RequestContext))]
    public partial class CodeTransparencyClient
    {
        /// <summary>
        /// Prefix for receipts with unknown/unrecognized issuers.
        /// </summary>
        private static string UnknownIssuerPrefix { get; } = "__unknown-issuer::";

        /// <summary>
        /// Trusted key storage used to verify receipts. The value can be set through the verification options.
        /// </summary>
        private CodeTransparencyTrustStore _trustStore = null;

        /// <summary>
        /// Indicates whether key resolution can fall back to network retrieval when a key is not found locally.
        /// </summary>
        private bool _trustStoreAllowNetworkFallback = true;

        internal CodeTransparencyClient(LedgerConnection connection)
        {
            _endpoint = connection.Endpoint;
            _apiVersion = new CodeTransparencyClientOptions(CodeTransparencyClientOptions.ServiceVersion.V2026_03_26).Version;
            ClientDiagnostics = connection.Options.CreateDiagnostics<CodeTransparencyClient>();
            Pipeline = connection.Pipeline;
        }

        internal static HttpPipelinePolicy CreateJwtPolicy(AzureKeyCredential credential) =>
            new AzureKeyCredentialPolicy(credential, AuthorizationHeader, AuthorizationApiKeyPrefix);

        /// <summary>
        /// Initializes a new instance of CodeTransparencyClient. The client will download its own
        /// TLS CA cert to perform server cert authentication.
        /// If the CA changes then there is a TTL which will help healing the long lived clients.
        /// </summary>
        /// <param name="endpoint"> The <see cref="Uri"/> to use. </param>
        /// <param name="credential"> A JWT based credential used to authenticate to the Service. </param>
        /// <param name="options"> The options for configuring the client. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/> is null. </exception>
        public CodeTransparencyClient(Uri endpoint, AzureKeyCredential credential, CodeTransparencyClientOptions options)
        {
            Argument.AssertNotNull(endpoint, nameof(endpoint));
            options ??= new CodeTransparencyClientOptions();
            ApplyRetryDefaults(options);
            string name = endpoint.Host.Split('.')[0];
            CodeTransparencyCertificateClient certificateClient = options.CreateCertificateClient();
            HttpPipelineTransportOptions transportOptions = CreateTlsCertAndTrustVerifier(name, certificateClient);

            ClientDiagnostics = new ClientDiagnostics(options, true);
            Pipeline = HttpPipelineBuilder.Build(
                options,
                new HttpPipelinePolicy[] { new CodeTransparencyRedirectPolicy(endpoint) },
                credential == null ?
                    Array.Empty<HttpPipelinePolicy>() :
                    new HttpPipelinePolicy[] { CreateJwtPolicy(credential) },
                transportOptions,
                new ResponseClassifier());
            _endpoint = endpoint;
            _apiVersion = options.Version;
        }

        /// <summary>
        /// Initializes a new instance of CodeTransparencyClient. The client will download its own
        /// TLS CA cert to perform server cert authentication.
        /// If the CA changes then there is a TTL which will help healing the long lived clients.
        /// </summary>
        /// <param name="endpoint"> The <see cref="Uri"/> to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/> is null. </exception>
        public CodeTransparencyClient(Uri endpoint) : this(endpoint, null, new CodeTransparencyClientOptions())
        {
        }

        /// <summary>
        /// Initializes a new instance of CodeTransparencyClient. The client will download its own
        /// TLS CA cert to perform server cert authentication.
        /// If the CA changes then there is a TTL which will help healing the long lived clients.
        /// </summary>
        /// <param name="endpoint"> The <see cref="Uri"/> to use. </param>
        /// <param name="options"> The options for configuring the client. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/> is null. </exception>
        public CodeTransparencyClient(Uri endpoint, CodeTransparencyClientOptions options) : this(endpoint, null, options)
        {
        }

        // Azure.Core RetryOptions defaults, treated as "unconfigured" so an explicit caller override wins.
        private const int FrameworkDefaultMaxRetries = 3;
        private static readonly TimeSpan s_frameworkDefaultRetryDelay = TimeSpan.FromSeconds(0.8);

        // Higher Code Transparency retry defaults. Registering an entry can stay pending for a while, and a
        // redirected read of a not-yet-committed entry is answered with a retriable 503, so allow more,
        // shorter-spaced (exponential) retries. Still fully overridable via CodeTransparencyClientOptions.Retry.
        private const int DefaultMaxRetries = 10;
        private static readonly TimeSpan s_defaultRetryDelay = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// Raises the retry defaults for pending-registration handling, without overriding values the
        /// caller has explicitly configured on <c>CodeTransparencyClientOptions.Retry</c>.
        /// </summary>
        internal static void ApplyRetryDefaults(ClientOptions options)
        {
            if (options.Retry.MaxRetries == FrameworkDefaultMaxRetries)
            {
                options.Retry.MaxRetries = DefaultMaxRetries;
            }

            if (options.Retry.Delay == s_frameworkDefaultRetryDelay)
            {
                options.Retry.Delay = s_defaultRetryDelay;
            }
        }

        private static List<(string IssuerHost, byte[] ReceiptBytes)> GetReceiptsFromTransparentStatementStatic(byte[] transparentStatementCoseSign1Bytes)
        {
            CoseSign1Message coseSign1Message = CoseMessage.DecodeSign1(transparentStatementCoseSign1Bytes);

            if (!coseSign1Message.UnprotectedHeaders.
            TryGetValue(new CoseHeaderLabel(CcfReceipt.CoseHeaderEmbeddedReceipts),
            out CoseHeaderValue embeddedReceipts))
            {
                throw new InvalidOperationException("embeddedReceipts not found");
            }

            CborReader cborReader = new CborReader(embeddedReceipts.EncodedValue);
            cborReader.ReadStartArray();

            var receiptList = new List<(string, byte[])>();
            while (cborReader.PeekState() != CborReaderState.EndArray)
            {
                var receipt = cborReader.ReadByteString();
                // the receipt could be from any other system and we can only validate the ones
                // that originate in our service instances and have an issuer we can parse
                // identify receipts with unknown issuers with appended index to avoid clashes
                // verification logic has a separate path to handle unknown issuers
                string issuer = string.Empty;
                try
                {
                    issuer = GetReceiptIssuerHostStatic(receipt);
                }
                catch (InvalidOperationException)
                {
                    issuer = UnknownIssuerPrefix + receiptList.Count;
                }
                receiptList.Add((issuer, receipt));
            }
            cborReader.ReadEndArray();

            return receiptList;
        }

        private static string GetReceiptIssuerHostStatic(byte[] receiptBytes)
        {
            CoseSign1Message coseSign1Message = CoseMessage.DecodeSign1(receiptBytes);

            if (!coseSign1Message.ProtectedHeaders.TryGetValue(new CoseHeaderLabel(CcfReceipt.CoseReceiptCwtMapLabel), out CoseHeaderValue cwtMap))
            {
                throw new InvalidOperationException("CWT Claims map not found in receipt.");
            }
            string issuer = CodeTransparencyCbor.GetStringValueFromCborMapByKey(cwtMap.EncodedValue.ToArray(), CcfReceipt.CoseReceiptCwtIssLabel);
            if (string.IsNullOrEmpty(issuer))
            {
                throw new InvalidOperationException("Issuer not found in receipt.");
            }
            return issuer;
        }

        /// <summary>
        /// Creates the transport option which will pull a custom TLS CA for the verification purposes.
        /// The CA is hosted in the confidential ledger identity service which in turn gets populated
        /// with the cert when the CCF enclave application boots.
        /// The client is expected to cache the CA cert as the verification will try to get this cert
        /// on each invocation.
        /// </summary>
        /// <param name="serviceName">which service to use to pull the cert from</param>
        /// <param name="certificateClient">identity service client to use for getting the CA cert</param>
        private static HttpPipelineTransportOptions CreateTlsCertAndTrustVerifier(string serviceName, CodeTransparencyCertificateClient certificateClient)
            => CreateTlsCertAndTrustVerifier(serviceName, certificateClient, static () => DateTime.Now);

        /// <summary>
        /// Test seam for <see cref="CreateTlsCertAndTrustVerifier(string, CodeTransparencyCertificateClient)"/>
        /// that allows the per-handshake verification time to be supplied by the caller. Production code uses
        /// the parameterless overload, which reads <see cref="DateTime.Now"/> on every handshake.
        /// </summary>
        /// <param name="serviceName">which service to use to pull the cert from.</param>
        /// <param name="certificateClient">identity service client to use for getting the CA cert.</param>
        /// <param name="verificationTimeProvider">
        /// Supplies the <see cref="X509ChainPolicy.VerificationTime"/> used for each validation. It is evaluated
        /// inside the callback (per handshake), never captured once when the callback is created, so a certificate
        /// reissued after the client was constructed is still validated against the current time.
        /// </param>
        internal static HttpPipelineTransportOptions CreateTlsCertAndTrustVerifier(string serviceName, CodeTransparencyCertificateClient certificateClient, Func<DateTime> verificationTimeProvider)
        {
            Argument.AssertNotNullOrEmpty(serviceName, nameof(serviceName));
            Argument.AssertNotNull(certificateClient, nameof(certificateClient));
            Argument.AssertNotNull(verificationTimeProvider, nameof(verificationTimeProvider));

            // The validation callback is shared for the lifetime of the client, but a fresh X509Chain is
            // built on every invocation (see ValidateServerCertificate). This keeps the chain's
            // VerificationTime current on each handshake and avoids sharing a non-thread-safe X509Chain
            // across concurrent handshakes.
            return new HttpPipelineTransportOptions
            {
                ServerCertificateCustomValidationCallback = args => ValidateServerCertificate(certificateClient, serviceName, args.Certificate, verificationTimeProvider)
            };
        }

        /// <summary>
        /// Validates a server certificate presented during the TLS handshake against the ledger identity
        /// TLS certificate pulled (and cached) from the identity service. The presented chain is accepted
        /// only if it is rooted in the ledger identity TLS certificate.
        /// </summary>
        /// <remarks>
        /// A fresh <see cref="X509Chain"/> is built on every call, for two reasons:
        /// <list type="bullet">
        /// <item><description>
        /// <see cref="X509ChainPolicy.VerificationTime"/> must reflect the current time at each handshake.
        /// Capturing it once at client construction freezes the timestamp, so a reissued node certificate
        /// (whose <c>NotBefore</c> is later than the frozen time) would be rejected as <c>NotTimeValid</c>,
        /// permanently failing every request until the process restarts.
        /// </description></item>
        /// <item><description>
        /// <see cref="X509Chain"/> is not thread-safe; a single shared instance cannot be mutated and
        /// have <see cref="X509Chain.Build(X509Certificate2)"/> called concurrently from parallel handshakes.
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <param name="certificateClient">identity service client used to get (and cache) the CA cert.</param>
        /// <param name="serviceName">which service to use to pull the cert from.</param>
        /// <param name="cert">the server certificate presented during the TLS handshake.</param>
        /// <returns><c>true</c> if the certificate chains to the ledger identity TLS certificate; otherwise <c>false</c>.</returns>
        internal static bool ValidateServerCertificate(CodeTransparencyCertificateClient certificateClient, string serviceName, X509Certificate2 cert)
            => ValidateServerCertificate(certificateClient, serviceName, cert, static () => DateTime.Now);

        /// <summary>
        /// Overload of <see cref="ValidateServerCertificate(CodeTransparencyCertificateClient, string, X509Certificate2)"/>
        /// that takes the verification time from <paramref name="verificationTimeProvider"/> instead of reading
        /// <see cref="DateTime.Now"/> directly, so tests can advance a clock between callback creation and invocation.
        /// </summary>
        /// <param name="certificateClient">identity service client used to get (and cache) the CA cert.</param>
        /// <param name="serviceName">which service to use to pull the cert from.</param>
        /// <param name="cert">the server certificate presented during the TLS handshake.</param>
        /// <param name="verificationTimeProvider">supplies the per-handshake <see cref="X509ChainPolicy.VerificationTime"/>.</param>
        /// <returns><c>true</c> if the certificate chains to the ledger identity TLS certificate; otherwise <c>false</c>.</returns>
        internal static bool ValidateServerCertificate(CodeTransparencyCertificateClient certificateClient, string serviceName, X509Certificate2 cert, Func<DateTime> verificationTimeProvider)
        {
            // Pull the TLS cert or get it from the cache
            ServiceIdentityResult identity = certificateClient.GetServiceIdentity(serviceName);

            // GetCertificate() parses and returns a fresh X509Certificate2 (native resource) on every handshake;
            // dispose it once validation is done so handles do not accumulate on long-lived clients.
            using X509Certificate2 identityServiceCert = identity.GetCertificate();
            return IsChainRootedIn(cert, identityServiceCert, verificationTimeProvider);
        }

        internal static bool IsChainRootedIn(X509Certificate2 cert, X509Certificate2 identityServiceCert, Func<DateTime> verificationTimeProvider)
        {
            // Build a fresh chain per validation so VerificationTime is current and the chain is not shared
            // across concurrent handshakes.
            using X509Chain certificateChain = new();

            // Revocation is not required by CCF. Hence revocation checks must be skipped to avoid validation failing unnecessarily.
            certificateChain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;

            // AllowUnknownCertificateAuthority will NOT allow validation of all unknown self-signed certificates.
            // It extends trust to the ExtraStore, which in this case contains the trusted ledger identity TLS certificate.
            // This makes it possible for validation of certificate chains terminating in the ledger identity TLS certificate to pass.
            // Note: .NET 5 introduced `CustomTrustStore` but we cannot use that here as we must support older versions of .NET.
            certificateChain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority;

            // Evaluate validity against the current time, per handshake. Do NOT capture this once per client.
            certificateChain.ChainPolicy.VerificationTime = verificationTimeProvider();

            // Add the ledger identity TLS certificate to the ExtraStore.
            certificateChain.ChainPolicy.ExtraStore.Add(identityServiceCert);

            // Validate the presented certificate chain, using the ChainPolicy defined above.
            // Note: this check will allow certificates signed by standard CAs as well as those signed by the ledger identity TLS certificate.
            bool isChainValid = certificateChain.Build(cert);
            if (!isChainValid)
                return false;

            // Ensure that the presented certificate chain passes validation only if it is rooted in the ledger identity TLS certificate.
            X509Certificate2 rootCert = certificateChain.ChainElements[certificateChain.ChainElements.Count - 1].Certificate;
            return rootCert.Thumbprint.Equals(identityServiceCert.Thumbprint, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Extracts the entry id from the Location header of a response.
        /// </summary>
        /// <param name="response">The response to extract the entry id from.</param>
        /// <returns>The entry id.</returns>
        public static string GetEntryIdFromLocation(Response response)
        {
            string entryId = TryGetEntryIdFromLocation(response);
            if (string.IsNullOrEmpty(entryId))
            {
                throw new RequestFailedException(response);
            }

            return entryId;
        }

        private static string TryGetEntryIdFromLocation(Response response)
        {
            if (!response.Headers.TryGetValue("Location", out string location) || string.IsNullOrEmpty(location))
            {
                return null;
            }

            const string entriesSegment = "/entries/";
            int index = location.LastIndexOf(entriesSegment, StringComparison.OrdinalIgnoreCase);
            string entryId = index >= 0 ? location.Substring(index + entriesSegment.Length) : location;

            int queryIndex = entryId.IndexOf('?');
            if (queryIndex >= 0)
            {
                entryId = entryId.Substring(0, queryIndex);
            }

            entryId = entryId.Trim('/');
            return string.IsNullOrEmpty(entryId) ? null : entryId;
        }

        /// <summary>
        /// Verify the receipt integrity against the COSE_Sign1 envelope
        /// and check if receipt was endorsed by the service public keys.
        /// This method expects the issuer in the receipt to match the CodeTransparencyClient client endpoint.
        /// Calls <see cref="CcfReceiptVerifier.Verify(byte[], byte[], CodeTransparencyVerificationKey)"/> for each receipt found in the transparent statement.
        /// </summary>
        /// <param name="signedStatementCoseSign1Bytes">Signed statement in Cose_Sign1 cbor bytes.</param>
        /// <param name="receiptCoseSign1Bytes">Receipt in COSE_Sign1 cbor bytes.</param>
        /// <exception cref="InvalidOperationException">Thrown when the verification fails.</exception>
        public virtual void RunTransparentStatementVerification(byte[] signedStatementCoseSign1Bytes, byte[] receiptCoseSign1Bytes)
        {
            CoseSign1Message inputSignedStatement = CoseMessage.DecodeSign1(signedStatementCoseSign1Bytes);
            inputSignedStatement.UnprotectedHeaders.Clear();
            CodeTransparencyVerificationKey verificationKey = GetServiceCertificateKey(receiptCoseSign1Bytes);
            CcfReceiptVerifier.Verify(receiptCoseSign1Bytes, inputSignedStatement.Encode(), verificationKey);
        }

        /// <summary>
        /// Verify the receipt integrity against the COSE_Sign1 envelope and (optionally) enforce issuer domain authorized-list rules.
        /// It will create an instance of CodeTransparencyClient for each issuer domain encountered in the verification process.
        /// </summary>
        /// <param name="transparentStatementCoseSign1Bytes">Receipt cbor or Cose_Sign1 (with an embedded receipt) bytes.</param>
        /// <param name="verificationOptions">Optional verification options. If null or if <see cref="CodeTransparencyVerificationOptions.AuthorizedDomains"/> is empty, all receipts are verified (original behavior).</param>
        /// <param name="clientOptions"> The options for configuring the client instances that download public keys required for verification. </param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when: no receipts exist; authorized-list is provided and no receipt matches any authorized domain; a unauthorized receipt exists while <see cref="UnauthorizedReceiptBehavior.FailIfPresent"/> is selected.
        /// </exception>
        /// <exception cref="AggregateException">Thrown containing individual failures encountered during verification.</exception>
        public static void VerifyTransparentStatement(byte[] transparentStatementCoseSign1Bytes, CodeTransparencyVerificationOptions verificationOptions = default, CodeTransparencyClientOptions clientOptions = default)
        {
            verificationOptions ??= new CodeTransparencyVerificationOptions();

            List<Exception> authorizedFailures = new List<Exception>();
            List<Exception> unauthorizedFailures = new List<Exception>();

            List<(string, byte[])> receiptList = GetReceiptsFromTransparentStatementStatic(transparentStatementCoseSign1Bytes);
            if (receiptList.Count == 0)
            {
                throw new InvalidOperationException("No receipts found in the transparent statement.");
            }

            Dictionary<string, CodeTransparencyClient> clientInstances = new Dictionary<string, CodeTransparencyClient>();

            var configuredAuthorizedList = verificationOptions?.AuthorizedDomains ?? Array.Empty<string>();
            bool userProvidedAuthorizedList = configuredAuthorizedList.Count > 0;
            HashSet<string> authorizedListNormalized = new(StringComparer.OrdinalIgnoreCase);
            if (userProvidedAuthorizedList)
            {
                foreach (var domain in configuredAuthorizedList)
                {
                    if (!string.IsNullOrWhiteSpace(domain) && !domain.StartsWith(UnknownIssuerPrefix))
                    {
                        authorizedListNormalized.Add(domain.Trim());
                    }
                }
            }

            // if no authorized domains are provided and the remaining ones are set to be ignored, then all receipts would be ignored
            if (authorizedListNormalized.Count == 0 && verificationOptions.UnauthorizedReceiptBehavior == UnauthorizedReceiptBehavior.IgnoreAll)
            {
                throw new InvalidOperationException("No receipts would be verified as no authorized domains were provided and the unauthorized receipt behavior is set to ignore all.");
            }

            // Tracking for behaviors
            HashSet<string> validAuthorizedDomainsEncountered = new(StringComparer.OrdinalIgnoreCase);
            HashSet<string> authorizedDomainsWithReceipt = new(StringComparer.OrdinalIgnoreCase);

            // Early failure if we must fail on presence of unauthorized receipts
            if (verificationOptions.UnauthorizedReceiptBehavior == UnauthorizedReceiptBehavior.FailIfPresent)
            {
                foreach ((string issuer, byte[] receiptBytes) in receiptList)
                {
                    if (!authorizedListNormalized.Contains(issuer))
                    {
                        throw new InvalidOperationException($"Receipt issuer '{issuer}' is not in the authorized domain list.");
                    }
                }
            }

            foreach ((string issuer, byte[] receiptBytes) in receiptList)
            {
                bool isAuthorized = authorizedListNormalized.Contains(issuer);
                if (isAuthorized)
                {
                    authorizedDomainsWithReceipt.Add(issuer);
                }

                // Determine if this receipt should be verified
                bool shouldVerify;
                if (isAuthorized)
                {
                    // Always verify receipts from authorized issuers; enforcement comes later.
                    shouldVerify = true;
                }
                else
                {
                    // Unauthorized receipts handled per options
                    shouldVerify = verificationOptions?.UnauthorizedReceiptBehavior switch
                    {
                        UnauthorizedReceiptBehavior.VerifyAll => true,
                        UnauthorizedReceiptBehavior.IgnoreAll => false,
                        UnauthorizedReceiptBehavior.FailIfPresent => false, // already handled in early phase
                        _ => true
                    };
                }

                if (!shouldVerify)
                {
                    continue;
                }

                if (issuer.StartsWith(UnknownIssuerPrefix))
                {
                    // Cannot verify receipts with unknown issuers
                    unauthorizedFailures.Add(new InvalidOperationException($"Cannot verify receipt with unknown issuer '{issuer}'."));
                    continue;
                }

                try
                {
                    if (!clientInstances.TryGetValue(issuer, out CodeTransparencyClient clientInstance))
                    {
                        clientInstance = new CodeTransparencyClient(new Uri($"https://{issuer}"), clientOptions);
                        if (verificationOptions?.TrustStore != null)
                        {
                            clientInstance._trustStore = verificationOptions.TrustStore;
                            clientInstance._trustStoreAllowNetworkFallback = verificationOptions.KeyResolutionMode == CodeTransparencyKeyResolutionMode.TrustStoreThenNetwork;
                        }
                        clientInstances[issuer] = clientInstance;
                    }
                    clientInstance.RunTransparentStatementVerification(transparentStatementCoseSign1Bytes, receiptBytes);

                    // If we reach here, verification succeeded
                    if (isAuthorized)
                    {
                        validAuthorizedDomainsEncountered.Add(issuer);
                    }
                }
                catch (Exception e)
                {
                    if (isAuthorized)
                    {
                        authorizedFailures.Add(e);
                    }
                    else
                    {
                        unauthorizedFailures.Add(e);
                    }
                }
            }

            // Post-processing based on authorized domain verification behavior (only applies to user-provided authorized list)
            switch (verificationOptions.AuthorizedReceiptBehavior)
            {
                case AuthorizedReceiptBehavior.VerifyAnyMatching:
                    if (authorizedListNormalized.Count > 0 && validAuthorizedDomainsEncountered.Count == 0)
                    {
                        authorizedFailures.Add(new InvalidOperationException("No valid receipts found for any authorized issuer domain."));
                    }
                    else
                    {
                        // If at least one authorized receipt is valid, clear authorized failures
                        authorizedFailures.Clear();
                    }
                    break;
                case AuthorizedReceiptBehavior.VerifyAllMatching:
                    // All receipts from authorized domains must be valid: i.e., any receipt from an authorized domain that failed adds failure (already captured) -> if any authorized domain had receipt but not all successful? We check failures now.
                    if (authorizedListNormalized.Count > 0 && authorizedDomainsWithReceipt.Count == 0)
                    {
                        authorizedFailures.Add(new InvalidOperationException("No valid receipts found for any authorized issuer domain."));
                    }
                    foreach (var domain in authorizedDomainsWithReceipt)
                    {
                        if (!validAuthorizedDomainsEncountered.Contains(domain))
                        {
                            authorizedFailures.Add(new InvalidOperationException($"A receipt from the required domain '{domain}' failed verification."));
                        }
                    }
                    break;
                case AuthorizedReceiptBehavior.RequireAll:
                    foreach (var domain in authorizedListNormalized)
                    {
                        if (!validAuthorizedDomainsEncountered.Contains(domain))
                        {
                            authorizedFailures.Add(new InvalidOperationException($"No valid receipt found for a required domain '{domain}'."));
                        }
                    }
                    break;
            }

            // Combine failures from both lists
            List<Exception> allFailures = new List<Exception>();
            allFailures.AddRange(authorizedFailures);
            allFailures.AddRange(unauthorizedFailures);

            if (allFailures.Count > 0)
            {
                throw new AggregateException(allFailures);
            }
        }

        /// <summary>
        /// Get the service certificate key from the JWKs service endpoint.
        /// </summary>
        /// <param name="receiptBytes">the COSE receipt bytes,
        /// see https://www.ietf.org/archive/id/draft-ietf-cose-merkle-tree-proofs-08.html#name-verifiable-data-structures-</param>
        /// <returns>The service certificate key (JWK)</returns>
        private CodeTransparencyVerificationKey GetServiceCertificateKey(byte[] receiptBytes)
        {
            string issuer = GetReceiptIssuerHostStatic(receiptBytes);

            // Validate issuer and CTS instance are matching
            if (!issuer.Equals(_endpoint.Host, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Issuer and service instance name are not matching.");
            }

            CodeTransparencyVerificationKeySet keySet = null;
            // Check if we have trusted keys for this domain
            bool foundInStore = _trustStore != null && _trustStore.TryGetKeys(issuer, out keySet);
            if (!foundInStore && _trustStoreAllowNetworkFallback)
            {
                // Get all the public keys from the JWKS endpoint
                keySet = GetPublicKeys().Value;
            }

            // Ensure a key set was obtained from either the trust store or the network
            if (keySet == null)
            {
                throw new InvalidOperationException($"No keys available for issuer '{issuer}'. Either a trust store is not configured or network resolution is disabled.");
            }

            // Ensure there is at least one key for the issuer
            if (keySet.Keys.Count == 0)
            {
                throw new InvalidOperationException("No keys found for the issuer.");
            }

            CoseSign1Message coseSign1Message = CoseMessage.DecodeSign1(receiptBytes);

            if (!coseSign1Message.ProtectedHeaders.TryGetValue(CoseHeaderLabel.KeyIdentifier, out CoseHeaderValue receiptKid))
            {
                throw new InvalidOperationException("KID not found.");
            }

            string kidAsString = Encoding.UTF8.GetString(receiptKid.GetValueAsBytes());
            if (!keySet.TryGetKey(kidAsString, out CodeTransparencyVerificationKey matchingKey))
            {
                throw new InvalidOperationException($"Key with ID '{kidAsString}' not found.");
            }

            return matchingKey;
        }

        internal HttpMessage CreateGetTransparencyConfigCborRequest(RequestContext context)
        {
            var message = Pipeline.CreateMessage(context, PipelineMessageClassifier200);
            var request = message.Request;
            request.Method = RequestMethod.Get;
            var uri = new RawRequestUriBuilder();
            uri.Reset(_endpoint);
            uri.AppendPath("/.well-known/transparency-configuration", false);
            uri.AppendQuery("api-version", _apiVersion, true);
            request.Uri = uri;
            request.Headers.Add("Accept", "application/cbor");
            return message;
        }

        /// <summary> Get the public keys used by the service to verify receipts. </summary>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw JWK Set JSON response returned from the service. </returns>
        public virtual Response GetPublicKeys(RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetPublicKeys");
            scope.Start();
            try
            {
                using HttpMessage message = CreateGetPublicKeysRequest(context);
                return Pipeline.ProcessMessage(message, context);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Get the public keys used by the service to verify receipts. </summary>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw JWK Set JSON response returned from the service. </returns>
        public virtual async Task<Response> GetPublicKeysAsync(RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetPublicKeys");
            scope.Start();
            try
            {
                using HttpMessage message = CreateGetPublicKeysRequest(context);
                return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Get the public keys used by the service to verify receipts, normalized to a key set. </summary>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual Response<CodeTransparencyVerificationKeySet> GetPublicKeys(CancellationToken cancellationToken = default)
        {
            Response response = GetPublicKeys(cancellationToken.ToRequestContext());
            CodeTransparencyVerificationKeySet value = CodeTransparencyKeyParser.ParseJwksJson(response.Content.ToMemory().Span);
            return Response.FromValue(value, response);
        }

        /// <summary> Get the public keys used by the service to verify receipts, normalized to a key set. </summary>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual async Task<Response<CodeTransparencyVerificationKeySet>> GetPublicKeysAsync(CancellationToken cancellationToken = default)
        {
            Response response = await GetPublicKeysAsync(cancellationToken.ToRequestContext()).ConfigureAwait(false);
            CodeTransparencyVerificationKeySet value = CodeTransparencyKeyParser.ParseJwksJson(response.Content.ToMemory().Span);
            return Response.FromValue(value, response);
        }

        /// <summary> List all service keys in COSE_Key_Set format. </summary>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw COSE_Key_Set CBOR response returned from the service. </returns>
        public virtual Response GetScittKeys(RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetScittKeys");
            scope.Start();
            try
            {
                using HttpMessage message = CreateGetScittKeysRequest(context);
                return Pipeline.ProcessMessage(message, context);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> List all service keys in COSE_Key_Set format. </summary>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw COSE_Key_Set CBOR response returned from the service. </returns>
        public virtual async Task<Response> GetScittKeysAsync(RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetScittKeys");
            scope.Start();
            try
            {
                using HttpMessage message = CreateGetScittKeysRequest(context);
                return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> List all service keys, normalized to a key set. </summary>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual Response<CodeTransparencyVerificationKeySet> GetScittKeys(CancellationToken cancellationToken = default)
        {
            Response response = GetScittKeys(cancellationToken.ToRequestContext());
            CodeTransparencyVerificationKeySet value = CodeTransparencyKeyParser.ParseCoseKeySet(response.Content.ToMemory());
            return Response.FromValue(value, response);
        }

        /// <summary> List all service keys, normalized to a key set. </summary>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual async Task<Response<CodeTransparencyVerificationKeySet>> GetScittKeysAsync(CancellationToken cancellationToken = default)
        {
            Response response = await GetScittKeysAsync(cancellationToken.ToRequestContext()).ConfigureAwait(false);
            CodeTransparencyVerificationKeySet value = CodeTransparencyKeyParser.ParseCoseKeySet(response.Content.ToMemory());
            return Response.FromValue(value, response);
        }

        /// <summary> Get a single service key by kid. </summary>
        /// <param name="kid"> Key ID (kid) of the SCITT key to retrieve. </param>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw COSE_Key CBOR response returned from the service. </returns>
        public virtual Response GetScittKey(string kid, RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetScittKey");
            scope.Start();
            try
            {
                Argument.AssertNotNullOrEmpty(kid, nameof(kid));

                using HttpMessage message = CreateGetScittKeyRequest(kid, context);
                return Pipeline.ProcessMessage(message, context);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Get a single service key by kid. </summary>
        /// <param name="kid"> Key ID (kid) of the SCITT key to retrieve. </param>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <returns> The raw COSE_Key CBOR response returned from the service. </returns>
        public virtual async Task<Response> GetScittKeyAsync(string kid, RequestContext context)
        {
            using DiagnosticScope scope = ClientDiagnostics.CreateScope("CodeTransparencyClient.GetScittKey");
            scope.Start();
            try
            {
                Argument.AssertNotNullOrEmpty(kid, nameof(kid));

                using HttpMessage message = CreateGetScittKeyRequest(kid, context);
                return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Get a single service key by kid, normalized to a verification key. </summary>
        /// <param name="kid"> Key ID (kid) of the SCITT key to retrieve. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual Response<CodeTransparencyVerificationKey> GetScittKey(string kid, CancellationToken cancellationToken = default)
        {
            Response response = GetScittKey(kid, cancellationToken.ToRequestContext());
            CodeTransparencyVerificationKey value = CodeTransparencyKeyParser.ParseCoseKey(response.Content.ToMemory());
            return Response.FromValue(value, response);
        }

        /// <summary> Get a single service key by kid, normalized to a verification key. </summary>
        /// <param name="kid"> Key ID (kid) of the SCITT key to retrieve. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        public virtual async Task<Response<CodeTransparencyVerificationKey>> GetScittKeyAsync(string kid, CancellationToken cancellationToken = default)
        {
            Response response = await GetScittKeyAsync(kid, cancellationToken.ToRequestContext()).ConfigureAwait(false);
            CodeTransparencyVerificationKey value = CodeTransparencyKeyParser.ParseCoseKey(response.Content.ToMemory());
            return Response.FromValue(value, response);
        }

        private static ResponseClassifier _responseClassifier200;
        private static ResponseClassifier ResponseClassifier200 => _responseClassifier200 ??= new StatusCodeClassifier(stackalloc ushort[] { 200 });
        private static ResponseClassifier _responseClassifier201202;
        private static ResponseClassifier ResponseClassifier201202 => _responseClassifier201202 ??= new StatusCodeClassifier(stackalloc ushort[] { 201, 202 });
        private static ResponseClassifier _responseClassifier200202;
        private static ResponseClassifier ResponseClassifier200202 => _responseClassifier200202 ??= new StatusCodeClassifier(stackalloc ushort[] { 200, 202 });
    }
}

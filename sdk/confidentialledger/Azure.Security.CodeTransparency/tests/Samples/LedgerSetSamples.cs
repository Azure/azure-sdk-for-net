// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Linq;
using System.Security.Cryptography.Cose;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.Security.CodeTransparency.Tests.Samples
{
    internal static class LedgerSetSamples
    {
        #region Snippet:CodeTransparencySet_Create
        public static CodeTransparencySetClient CreateClient(AzureKeyCredential credential)
        {
            var destinations = new[]
            {
                CodeTransparencyDestination.ReadWrite(new Uri("https://sign-a.confidential-ledger.azure.com")),
                CodeTransparencyDestination.ReadWrite(new Uri("https://sign-b.confidential-ledger.azure.com")),
                CodeTransparencyDestination.Read(new Uri("https://sign-history.confidential-ledger.azure.com"))
            };
            return new CodeTransparencySetClient(destinations, credential);
        }
        #endregion

        #region Snippet:CodeTransparencySet_Register
        public static async Task<CodeTransparencyRegistrationResult> RegisterAndVerifyAsync(
            CodeTransparencySetClient client, BinaryData signedStatement,
            Func<string, IReadOnlyList<string>, Task> saveAcceptedAsync,
            Action<CodeTransparencyRegistrationException> recordFailure,
            CancellationToken cancellationToken)
        {
            CodeTransparencyRegistrationResult result;
            try
            {
                var operation = await client.CreateEntryAsync(WaitUntil.Started, signedStatement, cancellationToken);
                await saveAcceptedAsync(operation.Id, operation.UncertainAttempts);
                result = (await operation.WaitForCompletionAsync(cancellationToken)).Value;
            }
            catch (CodeTransparencyRegistrationException error)
            {
                recordFailure(error);
                throw;
            }
            catch (OperationCanceledException ex) when (ex.InnerException is CodeTransparencyRegistrationException error)
            {
                recordFailure(error);
                throw;
            }

            // Only the original ledger is an acceptable issuer for this result.
            var origin = client.GetLedgerClient(result.Reference.LedgerName);
            origin.RunTransparentStatementVerification(signedStatement.ToArray(), result.Receipt.ToArray());
            return result;
        }
        #endregion

        #region Snippet:CodeTransparencySet_Resume
        public static async Task<BinaryData> ResumeAndReadAsync(
            CodeTransparencySetClient client, string savedId, BinaryData originalStatement,
            CancellationToken cancellationToken)
        {
            var operation = new CodeTransparencyRegistrationOperation(client, savedId);
            var result = (await operation.WaitForCompletionAsync(cancellationToken)).Value;
            var origin = client.GetLedgerClient(operation.Reference.LedgerName);
            origin.RunTransparentStatementVerification(originalStatement.ToArray(), result.Receipt.ToArray());
            return (await client.GetEntryStatementAsync(operation.Reference, cancellationToken)).Value;
        }
        #endregion

        #region Snippet:CodeTransparencySet_Named
        public static CodeTransparencyRegistrationOperation RegisterOnAssignedLedger(
            CodeTransparencySetClient client, string assignedLedger, BinaryData signedStatement)
        {
            return client.CreateEntryOnLedger(WaitUntil.Started, assignedLedger, signedStatement);
        }
        #endregion

        #region Snippet:CodeTransparencySet_SaveKeys
        public static async Task<BinaryData> GetTrustedKeysAsync(
            CodeTransparencySetClient client, IEnumerable<CodeTransparencyDestination> approvedDestinations,
            CancellationToken cancellationToken)
        {
            var store = new CodeTransparencyTrustStore();
            foreach (var destination in approvedDestinations)
            {
                var origin = client.GetLedgerClient(destination.LedgerName);
                var keys = await origin.GetPublicKeysAsync(cancellationToken);
                store.SetKeys(destination.Endpoint.Host, keys.Value);
            }
            return store.ToBinaryData();
        }
        #endregion

        #region Snippet:CodeTransparencySet_VerifyOffline
        public static void VerifyOffline(string expectedIssuer, string expectedEntryId,
            byte[] originalStatement, byte[] receipt, BinaryData savedKeys)
        {
            if (string.IsNullOrWhiteSpace(expectedIssuer) || string.IsNullOrEmpty(expectedEntryId) ||
                CcfReceipt.GetRegistrationTransactionId(receipt) != expectedEntryId)
            {
                throw new InvalidOperationException("Missing issuer or mismatched registration.");
            }

            // Build the evidence from our original statement and just this registration's receipt.
            var statement = CoseMessage.DecodeSign1(originalStatement);
            statement.UnprotectedHeaders.Clear();
            var writer = new CborWriter();
            writer.WriteStartArray(1);
            writer.WriteByteString(receipt);
            writer.WriteEndArray();
            statement.UnprotectedHeaders[new CoseHeaderLabel(CcfReceipt.CoseHeaderEmbeddedReceipts)] =
                CoseHeaderValue.FromEncodedValue(writer.Encode());

            var options = new CodeTransparencyVerificationOptions
            {
                AuthorizedDomains = { expectedIssuer },
                AuthorizedReceiptBehavior = AuthorizedReceiptBehavior.VerifyAllMatching,
                UnauthorizedReceiptBehavior = UnauthorizedReceiptBehavior.FailIfPresent,
                TrustStore = CodeTransparencyTrustStore.FromBinaryData(savedKeys),
                KeyResolutionMode = CodeTransparencyKeyResolutionMode.TrustStoreOnly
            };
            CodeTransparencyClient.VerifyTransparentStatement(statement.Encode(), options);
        }
        #endregion

        #region Snippet:CodeTransparencySet_Configure
        public static void AddSigningLedgers(IServiceCollection services, IConfiguration configuration, AzureKeyCredential credential)
        {
            var members = configuration.GetRequiredSection("SigningLedgers").GetChildren().Select(member =>
            {
                var endpoint = new Uri(member["endpoint"] ?? throw new InvalidOperationException("Missing endpoint."));
                return member["access"] switch
                {
                    "readwrite" => CodeTransparencyDestination.ReadWrite(endpoint),
                    "read" => CodeTransparencyDestination.Read(endpoint),
                    _ => throw new InvalidOperationException("Expected readwrite or read.")
                };
            }).ToArray();

            services.AddSingleton(_ => new CodeTransparencySetClient(members, credential,
                new CodeTransparencySetClientOptions
                {
                    WriteStrategy = CodeTransparencyWriteStrategy.Ordered,
                    MaxAdditionalPasses = 0
                }));
        }
        #endregion
    }
}

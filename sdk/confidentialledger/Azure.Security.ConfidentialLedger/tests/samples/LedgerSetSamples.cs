// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Security.ConfidentialLedger.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.Security.ConfidentialLedger.Tests.samples
{
    internal static class LedgerSetSamples
    {
        #region Snippet:ConfidentialLedgerSet_Create
        public static ConfidentialLedgerSetClient CreateClient(TokenCredential credential)
        {
            var destinations = new[]
            {
                ConfidentialLedgerDestination.ReadWrite(new Uri("https://audit-a.confidential-ledger.azure.com")),
                ConfidentialLedgerDestination.ReadWrite(new Uri("https://audit-b.confidential-ledger.azure.com")),
                ConfidentialLedgerDestination.Read(new Uri("https://audit-history.confidential-ledger.azure.com"))
            };
            return new ConfidentialLedgerSetClient(destinations, credential);
        }
        #endregion

        #region Snippet:ConfidentialLedgerSet_Append
        public static async Task<ConfidentialLedgerWriteResult> AppendAsync(
            ConfidentialLedgerSetClient client, string eventJson,
            Func<string, IReadOnlyList<string>, Task> saveAcceptedAsync,
            Action<ConfidentialLedgerWriteException> recordFailure,
            CancellationToken cancellationToken)
        {
            try
            {
                var operation = await client.PostLedgerEntryAsync(
                    WaitUntil.Started, new LedgerEntry(eventJson), collectionId: "orders",
                    cancellationToken: cancellationToken);

                // Checkpoint before waiting. Give storage its own cancellation budget.
                await saveAcceptedAsync(operation.Id, operation.UncertainAttempts);
                return (await operation.WaitForCompletionAsync(cancellationToken)).Value;
            }
            catch (ConfidentialLedgerWriteException error)
            {
                recordFailure(error);
                throw;
            }
            catch (OperationCanceledException ex) when (ex.InnerException is ConfidentialLedgerWriteException error)
            {
                recordFailure(error);
                throw;
            }
        }
        #endregion

        #region Snippet:ConfidentialLedgerSet_Resume
        public static async Task<LedgerQueryResult> ResumeAndReadAsync(
            ConfidentialLedgerSetClient client, string savedId, CancellationToken cancellationToken)
        {
            var operation = new ConfidentialLedgerWriteOperation(client, savedId);
            await operation.WaitForCompletionAsync(cancellationToken);
            return (await client.GetLedgerEntryAsync(operation.Reference, cancellationToken)).Value;
        }
        #endregion

        #region Snippet:ConfidentialLedgerSet_Named
        public static ConfidentialLedgerWriteOperation AppendToAssignedLedger(
            ConfidentialLedgerSetClient client, string assignedLedger, string eventJson)
        {
            return client.PostEntryToLedger(WaitUntil.Started, assignedLedger,
                new LedgerEntry(eventJson), collectionId: "orders");
        }
        #endregion

        #region Snippet:ConfidentialLedgerSet_Receipt
        public static TransactionReceipt GetReceiptWithExpectedClaim(
            ConfidentialLedgerSetClient client, string savedId, string expectedContents)
        {
            var reference = ConfidentialLedgerEntryReference.Parse(savedId);
            var origin = client.GetLedgerClient(reference.LedgerName);
            TransactionReceipt receipt = origin.GetReceipt(reference.TransactionId).Value;
            if (receipt.State != ConfidentialLedgerQueryState.Ready ||
                receipt.TransactionId != reference.TransactionId || receipt.Receipt == null)
            {
                throw new InvalidOperationException("The expected receipt is not available.");
            }

            // Check the claim against the application record. This does not verify the proof.
            string expectedCollection = reference.CollectionId ?? "subledger:0";
            if (!receipt.ApplicationClaims.Any(claim =>
                claim.Kind == ApplicationClaimKind.LedgerEntry && claim.LedgerEntry != null &&
                claim.LedgerEntry.CollectionId == expectedCollection &&
                claim.LedgerEntry.Contents == expectedContents))
            {
                throw new InvalidOperationException("The expected ledger entry claim is missing.");
            }
            return receipt;
        }
        #endregion

        #region Snippet:ConfidentialLedgerSet_Configure
        public static void AddAuditLedgers(IServiceCollection services, IConfiguration configuration, TokenCredential credential)
        {
            var members = configuration.GetRequiredSection("AuditLedgers").GetChildren().Select(member =>
            {
                var endpoint = new Uri(member["endpoint"] ?? throw new InvalidOperationException("Missing endpoint."));
                return member["access"] switch
                {
                    "readwrite" => ConfidentialLedgerDestination.ReadWrite(endpoint),
                    "read" => ConfidentialLedgerDestination.Read(endpoint),
                    _ => throw new InvalidOperationException("Expected readwrite or read.")
                };
            }).ToArray();

            services.AddSingleton(_ => new ConfidentialLedgerSetClient(members, credential,
                new ConfidentialLedgerSetClientOptions
                {
                    WriteStrategy = ConfidentialLedgerWriteStrategy.Ordered,
                    MaxAdditionalPasses = 0
                }));
        }
        #endregion
    }
}

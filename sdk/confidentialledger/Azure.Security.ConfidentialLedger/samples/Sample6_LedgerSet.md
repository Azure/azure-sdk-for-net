# Writing to a ledger set (preview)

A set can keep accepting **new, independent events** when one ledger is unavailable. It doesn't copy entries. After a ledger accepts a write, another ledger can't complete it or serve its history. If you need a single ordered history, keep using one ledger.

Install `Azure.Security.ConfidentialLedger` with `--prerelease`. The examples use `Azure`, `Azure.Core`, `Azure.Security.ConfidentialLedger` and `Azure.Security.ConfidentialLedger.Models`. See [deployment, retries and rollover](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/ledger-sets.md) before enabling more than one writer.

## Create a long-lived client

Start with just the first `ReadWrite` destination. Replace the example URLs with your ledger URIs. The example shows a second writer enabled after the application can resolve saved references. `Read` keeps an old ledger accessible without giving it new automatic writes.

```C# Snippet:ConfidentialLedgerSet_Create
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
```

Use one credential with the required permissions on every destination, for example a managed identity in Azure. The client also accepts a caller-owned `X509Certificate2` with its private key for mutual TLS. Keep it alive while the set is in use. TLS verification is mandatory, and members never use the standalone client's read failover or Ledger Gateway.

## Save acceptance before waiting for commitment

Include a stable business event ID in `eventJson`. In `saveAcceptedAsync`, copy the operation ID and uncertain attempts into the caller's event record before saving it. `recordFailure` only copies the recovery fields described below into that record and must not throw. Persist them in the caller's error handler. If storage also fails, retain both errors and retry saving the record, not appending again. Don't serialize the whole exception or log its service response.

```C# Snippet:ConfidentialLedgerSet_Append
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
```

`WaitUntil.Started` means **locally accepted**, not committed. `operation.Reference` contains the ledger name, native transaction ID and returned collection, including the effective default when you omit `collectionId`. `operation.Id` is its versioned string representation. `WaitUntil.Completed` waits for a matching `Committed` status in the original call. Neither waiting nor resuming can append again.

On a `ConfidentialLedgerWriteException`, keep `LedgerName`, `Outcome`, `TransactionId`, `Reference` when available, and **all** `UncertainAttempts`. For an accepted write with a usable reference, resume rather than repost. If the outcome is uncertain, the ID was invalidated, or checkpoint storage failed, reconcile using your event record first. See [handling failures](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/ledger-sets.md#handling-failures) for cancellation and duplicates.

## Resume on the original ledger

After a restart, pass the saved ID to a new operation. The client can have a different member order, but must still list the original ledger. The constructor does no network I/O.

```C# Snippet:ConfidentialLedgerSet_Resume
public static async Task<LedgerQueryResult> ResumeAndReadAsync(
    ConfidentialLedgerSetClient client, string savedId, CancellationToken cancellationToken)
{
    var operation = new ConfidentialLedgerWriteOperation(client, savedId);
    await operation.WaitForCompletionAsync(cancellationToken);
    return (await client.GetLedgerEntryAsync(operation.Reference, cancellationToken)).Value;
}
```

If commitment is already known, use `ConfidentialLedgerEntryReference.Parse(savedId)` and `GetLedgerEntryAsync` directly. A historical read can still be `Loading`. Check for `ConfidentialLedgerQueryState.Ready` before using `Entry`; retry the read at the same origin if necessary. If you only have a legacy transaction ID, construct a reference with the **known** ledger name and collection. Never search for the first ledger that returns that ID.

## Keep related events together

The default is round-robin, not collection affinity. Use the named overload for every writer to a stream that requires one origin. It never switches ledgers, even on failure. Checkpoint and wait on the returned operation as above.

Tags require public ledgers. Omit `tags` for private ledgers such as those in the deployment example. Set appends reject pre- and post-hooks; use the native client for hooks.

```C# Snippet:ConfidentialLedgerSet_Named
public static ConfidentialLedgerWriteOperation AppendToAssignedLedger(
    ConfidentialLedgerSetClient client, string assignedLedger, string eventJson)
{
    return client.PostLedgerEntry(WaitUntil.Started, assignedLedger,
        new LedgerEntry(eventJson), collectionId: "orders");
}
```

`GetLedgerClient(name)` returns a single-ledger client for current values, ranges, tags, receipts and administration. Direct writes on it use **native retries**, not the set's submission safeguards.

## Retrieve a receipt and check its claim

For a committed write with a known collection, this example requires a receipt with a matching ledger entry claim. A receipt can still be loading, and not all transactions have this kind of claim.

```C# Snippet:ConfidentialLedgerSet_Receipt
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
    if (!receipt.ApplicationClaims.Any(claim =>
        claim.Kind == ApplicationClaimKind.LedgerEntry && claim.LedgerEntry != null &&
        claim.LedgerEntry.CollectionId == reference.CollectionId &&
        claim.LedgerEntry.Contents == expectedContents))
    {
        throw new InvalidOperationException("The expected ledger entry claim is missing.");
    }
    return receipt;
}
```

This compares application data only. It is **not proof verification**. Follow the [receipt verification guidance](https://learn.microsoft.com/azure/confidential-ledger/verify-write-transaction-receipts) for the original ledger, including verifying the claims digest. Protect the receipt and claims: they can contain the original contents and secret material.

## Configure ordered writers with dependency injection

Put the reviewed `destinations` array from the [deployment example](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/ledger-sets.md#deploy-independent-ledgers) under `AuditLedgers` in trusted application configuration. This example uses `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection` and `System.Linq`. The host owns the singleton's lifetime.

```C# Snippet:ConfidentialLedgerSet_Configure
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
```

`Ordered` starts with the first eligible writer on each call. Zero additional passes still allows one attempt per eligible writer when safe. Ordered placement doesn't serialize callers or guarantee a global order.

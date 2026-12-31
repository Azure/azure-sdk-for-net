# Route writes across multiple ledgers (preview)

`ConfidentialLedgerSetClient` can route **new, independent events** to another ledger during an outage. A ledger set is the list of destinations you configure on the client. It doesn't copy entries. After a ledger accepts a write, another ledger can't complete it or serve its history. If you need a single ordered history, keep using one ledger.

Install `Azure.Security.ConfidentialLedger` with `--prerelease`. The examples use `Azure`, `Azure.Core`, `Azure.Security.ConfidentialLedger` and `Azure.Security.ConfidentialLedger.Models`.

## Create a long-lived client

Use one to ten distinct Azure public cloud ledger endpoints. Start with your existing ledger as the only `ReadWrite` destination. Enable a second writer only when it can accept the same events and all readers can resolve references from either ledger. The example also keeps a historical ledger as `Read`, which excludes it from automatic writes without changing permissions.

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

The set and its child clients share a token cache per ledger and request initial tokens without Continuous Access Evaluation (CAE). The set doesn't replay a submission or poll in response to an authentication challenge. Direct calls on a child retain native challenge handling.

Use `ConfidentialLedgerSetClientOptions.Diagnostics` to set an application ID or configure logging and tracing before constructing the client. Content logging and custom logging allowlists are opt-in on the set. Leave them off to avoid exposing ledger data.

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

On a `ConfidentialLedgerWriteException`, keep `LedgerName`, `Outcome`, `TransactionId`, `Reference` when available, and **all** `UncertainAttempts`. Cancellation can carry the same exception in `InnerException`. For an accepted write with a usable reference, resume rather than repost. If the outcome is uncertain, the ID was invalidated, or checkpoint storage failed, reconcile using your event record first.

Don't wrap the append in an unconditional retry. `IsAmbiguousWriteRetryEnabled` is off by default. Enabling it can create duplicates, even on one ledger. A later success doesn't rule out an earlier write. The client never resubmits after observing acceptance.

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

If commitment is already known, use `ConfidentialLedgerEntryReference.Parse(savedId)` and `GetLedgerEntryAsync` directly. For a legacy transaction ID, use `new ConfidentialLedgerEntryReference(ledgerName, transactionId, collectionId)` with the **known** original ledger and collection. Never search for the first ledger that returns that ID.

Even after commitment, a replica can lag. If the read returns `Loading` or throws `RequestFailedException` with `406 UncommittedLedgerEntry` or `404 UnknownLedgerEntry`, retry only the read on the original ledger with a delay and a deadline. Don't retry `404 InvalidTransactionId` as replica lag. Check for `ConfidentialLedgerQueryState.Ready` before using `Entry`.

## Keep related events together

The default is round-robin, not collection affinity. If a stream requires one origin, use `PostEntryToLedger` or `PostEntryToLedgerAsync` for every write to that stream. The client never switches ledgers for that write, even on failure. Checkpoint and wait on the returned operation as above.

Tags require public ledgers. Omit `tags` for private ledgers. The set client rejects pre- and post-hooks; use the single-ledger client for hooks.

```C# Snippet:ConfidentialLedgerSet_Named
public static ConfidentialLedgerWriteOperation AppendToAssignedLedger(
    ConfidentialLedgerSetClient client, string assignedLedger, string eventJson)
{
    return client.PostEntryToLedger(WaitUntil.Started, assignedLedger,
        new LedgerEntry(eventJson), collectionId: "orders");
}
```

`GetLedgerClient(name)` returns a single-ledger client for current values, ranges, tags, receipts and administration. Direct writes use the child's built-in retry defaults, not the set's safeguards. They can create duplicates even when `ClientOptions.Default.Retry.MaxRetries` is zero.

## Retrieve a receipt and check its claim

For a committed write, this example requires a receipt with a matching ledger entry claim. An omitted collection ID means the default collection (`subledger:0`), not any collection. A receipt can still be loading, and not all transactions have this kind of claim.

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
```

This compares application data only. It is **not proof verification**. Follow the [receipt verification guidance](https://learn.microsoft.com/azure/confidential-ledger/verify-write-transaction-receipts) for the original ledger, including verifying the claims digest. Protect the receipt and claims: they can contain the original contents and secret material.

## Configure ordered writers with dependency injection

Put the approved endpoints in preference order in trusted application configuration. Choose `access` in the application, independently of how you deployed the ledgers.

```json
{
  "AuditLedgers": [
    { "endpoint": "https://audit-a.confidential-ledger.azure.com", "access": "readwrite" },
    { "endpoint": "https://audit-b.confidential-ledger.azure.com", "access": "readwrite" },
    { "endpoint": "https://audit-history.confidential-ledger.azure.com", "access": "read" }
  ]
}
```

This example uses `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection` and `System.Linq`. The host owns the singleton's lifetime. The client takes a snapshot at construction. When changing writers, keep previous origins available for reads and pending operations.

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

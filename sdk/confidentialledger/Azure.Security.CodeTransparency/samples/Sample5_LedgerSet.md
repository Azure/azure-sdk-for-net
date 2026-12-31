# Route registrations across multiple ledgers (preview)

`CodeTransparencySetClient` routes new registrations across independent Signing Transparency ledgers. A ledger set is the list of destinations you configure on the client. It doesn't replicate statements or receipts. Once a ledger accepts a registration, an outage there can still prevent that registration from completing. Don't release an artifact until its required evidence has been obtained and verified.

Install `Azure.Security.CodeTransparency` with `--prerelease`. The examples use `Azure` and `Azure.Security.CodeTransparency`.

## Create a long-lived client

Use one to ten distinct Azure public cloud ledger endpoints. Start with one `ReadWrite` destination. You need authorization to register directly with each writer. Installing the SDK or being able to read a ledger doesn't grant that access. Add a writer only after validating its registration policy, authentication and verifier configuration. The example shows two enabled writers and a `Read` destination excluded from automatic registrations.

```C# Snippet:CodeTransparencySet_Create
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
```

Supply an `AzureKeyCredential` containing a [valid JWT](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/Azure.Security.CodeTransparency/samples/Sample3_UseYourCredentials.md), without the `Bearer` prefix. Renew it with `credential.Update(newToken)` before expiry. Where every ledger explicitly permits registration without a token, use the constructor without a credential. The client never switches to anonymous access on an authentication failure. You still need a signed COSE statement.

Use `CodeTransparencySetClientOptions.Diagnostics` to set an application ID or configure logging and tracing before constructing the client. Content logging and custom logging allowlists are opt-in on the set. Leave them off to avoid exposing signed statements and receipts.

## Checkpoint, wait and verify

Use the **original** signed COSE_Sign1 bytes and retain them for verification. In `saveAcceptedAsync`, copy the operation ID and uncertain attempts into the caller's registration record before saving it with a separate storage cancellation budget. `recordFailure` only copies the recovery fields into that record and must not throw. Persist them in the caller's error handler. If storage also fails, retain both errors and retry saving the record, not registering again.

```C# Snippet:CodeTransparencySet_Register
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
```

`WaitUntil.Started` can return after local acceptance (HTTP 303), before a receipt is ready. `WaitUntil.Completed` waits for the receipt in the original call. It doesn't request `waitForCommit=true` on the POST. After a 303, the client polls the accepting ledger for the receipt. If the service returns an inline receipt (HTTP 201), no poll is needed.

The operation checks the entry ID against the receipt but **does not verify** the proof. The example verifies the receipt against the original statement using the selected ledger's client. That synchronous verification can contact the ledger for keys and is separate from the operation timeout.

On a `CodeTransparencyRegistrationException`, keep `LedgerName`, `Outcome`, `EntryId`, the available `Reference` and all `UncertainAttempts`. Cancellation can carry the same exception in `InnerException`. If evidence retrieval or verification fails, withhold success and reconcile; don't restart the entire registration.

Don't wrap registration in an unconditional retry. `IsAmbiguousWriteRetryEnabled` is off by default. Enabling it can produce multiple valid registrations and receipts. A later success doesn't rule out an earlier registration. The client never resubmits after observing acceptance.

## Resume and retrieve a transparent statement

After a restart, use a client that still lists the original ledger. Resuming needs only the saved operation ID; the original statement below is needed for verification, not polling.

```C# Snippet:CodeTransparencySet_Resume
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
```

The final GET is optional. It downloads a transparent statement, not the bytes verified in the preceding step. Verify any downloaded evidence before relying on it. To read an already completed entry directly, pass `CodeTransparencyEntryReference.Parse(savedId)` to `GetEntryStatementAsync`. For a legacy entry ID, use `new CodeTransparencyEntryReference(ledgerName, entryId)` with the **known** original ledger.

## Use strict placement

Round-robin is the default. When related statements must use the same ledger, use `CreateEntryOnLedger` or `CreateEntryOnLedgerAsync` for every registration. Checkpoint and verify as above. A named registration never switches to another ledger.

```C# Snippet:CodeTransparencySet_Named
public static CodeTransparencyRegistrationOperation RegisterOnAssignedLedger(
    CodeTransparencySetClient client, string assignedLedger, BinaryData signedStatement)
{
    return client.CreateEntryOnLedger(WaitUntil.Started, assignedLedger, signedStatement);
}
```

Use `GetLedgerClient(name)` for other single-ledger operations. Direct registrations use the child's built-in retry defaults, not the set's safeguards. They can create duplicates even when `ClientOptions.Default.Retry.MaxRetries` is zero.

## Verify offline

While online, obtain the public keys from each approved ledger using its pinned client. Store the resulting data in integrity-protected storage. Archive approved historical keys across rotations: `SetKeys` replaces an issuer's key set, it doesn't merge keys.

```C# Snippet:CodeTransparencySet_SaveKeys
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
```

Resolve the saved `Reference.LedgerName` in the approved inventory. Pass that destination's `Endpoint.Host` as `expectedIssuer`, and `Reference.EntryId` as `expectedEntryId`. Don't take either from unverified evidence. The example uses `System.Security.Cryptography.Cose` and `System.Formats.Cbor`. It attaches just the selected receipt to the original statement. The service and native verifier exclude unprotected headers from the registered statement digest.

```C# Snippet:CodeTransparencySet_VerifyOffline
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
```

Use a populated trust store with `TrustStoreOnly` to prevent network fallback. For a known registration, authorize only the expected origin. For a separate policy accepting evidence from any approved writer, use an explicit, nonempty list of issuer domains with `VerifyAllMatching` or `VerifyAnyMatching` as appropriate and reject unauthorized issuers. `RequireAll` would require a receipt from **every** listed domain, not one routed registration. Registration evidence doesn't establish signer identity, artifact integrity or authorization to sign; apply those checks separately.

## Configure ordered writers with dependency injection

Put the approved endpoints in preference order in trusted application configuration. The `access` setting controls automatic registration, not permissions.

```json
{
  "SigningLedgers": [
    { "endpoint": "https://sign-a.confidential-ledger.azure.com", "access": "readwrite" },
    { "endpoint": "https://sign-b.confidential-ledger.azure.com", "access": "readwrite" },
    { "endpoint": "https://sign-history.confidential-ledger.azure.com", "access": "read" }
  ]
}
```

This example uses `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection` and `System.Linq`. The host owns the singleton's lifetime. The client takes a snapshot at construction. When changing writers, keep previous issuers available for pending registrations and verification.

```C# Snippet:CodeTransparencySet_Configure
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
```

`Ordered` prefers the first available writer on each call. Zero additional passes still permits moving to another eligible writer after a proven pre-submission failure.

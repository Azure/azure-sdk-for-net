// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Azure.Data.Cosmos;

/// <summary>Batch completion and ordered operation results. Status codes are reported, not interpreted as a commit verdict.</summary>
public sealed class CosmosTransactionalBatchResponse
{
    internal CosmosTransactionalBatchResponse(CosmosResponse response, CosmosResponse setup, int count)
    {
        Response = response;
        SetupResponse = setup;
        try
        {
            OperationResults = Decode(response.Content, count);
        }
        catch (Exception ex) when (ex is JsonException or DecoderFallbackException or InvalidOperationException)
        {
            // A malformed result does not mean the transaction was rolled back. Preserve the actual envelope and metadata.
            ex.Data[nameof(CosmosResponse)] = response;
            throw;
        }
    }

    /// <summary>Raw batch completion, including the original envelope and headers.</summary>
    public CosmosResponse Response { get; }
    /// <summary>Container metadata read used to validate the complete key; separate from batch execution.</summary>
    public CosmosResponse SetupResponse { get; }
    /// <summary>Owned diagnostics for batch execution, excluding the separate setup read.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Response.DiagnosticsSnapshot;
    /// <summary>Outer HTTP status. Individual statuses can differ, even on a successful completion.</summary>
    public int Status => Response.Status;
    /// <summary>Total RU cost, including the metadata read; do not add individual result charges to this figure.</summary>
    public double RequestCharge => Response.RequestCharge + (SetupResponse?.RequestCharge ?? 0);
    /// <summary>Batch activity ID, falling back to the setup activity ID when absent.</summary>
    public string ActivityId => string.IsNullOrEmpty(Response.ActivityId) ? SetupResponse?.ActivityId : Response.ActivityId;
    /// <summary>Session token returned by the batch.</summary>
    public string SessionToken => Response.SessionToken;
    /// <summary>Batch-level ETag. Individual item ETags are on the results.</summary>
    public string ETag => Response.ETag;
    /// <summary>The raw JSON array as reported by the driver.</summary>
    public BinaryData Content => Response.Content;
    /// <summary>Retry delay reported for the batch, or zero when absent.</summary>
    public TimeSpan RetryAfter => Response.Headers.TryGetValue("x-ms-retry-after-ms", out string value) &&
        long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long ms) && ms <= MaxRetryMilliseconds
        ? TimeSpan.FromTicks(ms * TimeSpan.TicksPerMillisecond) : TimeSpan.Zero;
    /// <summary>Exactly one result per submitted operation, in submission order, including failed dependencies.</summary>
    public IReadOnlyList<CosmosTransactionalBatchResult> OperationResults { get; }

    private const long MaxRetryMilliseconds = long.MaxValue / TimeSpan.TicksPerMillisecond;

    internal static IReadOnlyList<CosmosTransactionalBatchResult> Decode(BinaryData body, int expected)
    {
        if (body == null || expected < 1) throw new JsonException("A batch completion must contain at least one result.");
        var bytes = body.ToMemory();
        CosmosItemJson.Utf8.GetCharCount(bytes.Span);
        using var doc = JsonDocument.Parse(bytes);
        var array = doc.RootElement;
        if (array.ValueKind != JsonValueKind.Array || array.GetArrayLength() != expected)
            throw new JsonException($"Expected a batch result array with {expected} entries.");
        var results = new CosmosTransactionalBatchResult[expected];
        int i = 0;
        foreach (var entry in array.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object) throw new JsonException($"Result {i} is not an object.");
            int status = 0;
            long subStatus = 0, retryMs = 0;
            double charge = 0;
            string etag = null;
            BinaryData resource = null;
            foreach (var field in entry.EnumerateObject())
            {
                JsonElement v = field.Value;
                // Driver versions have emitted both subStatusCode and substatusCode.
                if (field.Name.Equals("statusCode", StringComparison.OrdinalIgnoreCase))
                {
                    if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out status) || status is < 1 or > ushort.MaxValue)
                        throw new JsonException($"Invalid statusCode for result {i}.");
                }
                else if (field.Name.Equals("substatusCode", StringComparison.OrdinalIgnoreCase))
                {
                    if (v.ValueKind != JsonValueKind.Null && (v.ValueKind != JsonValueKind.Number || !v.TryGetInt64(out subStatus) || subStatus is < 0 or > uint.MaxValue))
                        throw new JsonException($"Invalid substatusCode for result {i}.");
                }
                else if (field.Name.Equals("requestCharge", StringComparison.OrdinalIgnoreCase))
                {
                    if (v.ValueKind != JsonValueKind.Null && (v.ValueKind != JsonValueKind.Number || !v.TryGetDouble(out charge) || !double.IsFinite(charge) || charge < 0))
                        throw new JsonException($"Invalid requestCharge for result {i}.");
                }
                else if (field.Name.Equals("retryAfterMilliseconds", StringComparison.OrdinalIgnoreCase))
                {
                    if (v.ValueKind != JsonValueKind.Null && (v.ValueKind != JsonValueKind.Number || !v.TryGetInt64(out retryMs) || retryMs is < 0 or > MaxRetryMilliseconds))
                        throw new JsonException($"Invalid retryAfterMilliseconds for result {i}.");
                }
                else if (field.Name.Equals("eTag", StringComparison.OrdinalIgnoreCase))
                {
                    if (v.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)) throw new JsonException($"Invalid eTag for result {i}.");
                    etag = v.GetString();
                }
                else if (field.Name.Equals("resourceBody", StringComparison.OrdinalIgnoreCase))
                {
                    resource = BinaryData.FromString(v.GetRawText()); // Preserve numeric lexemes, escapes, and explicit JSON null.
                }
            }
            if (status == 0) throw new JsonException($"Missing statusCode for result {i}.");
            results[i++] = new(status, subStatus, charge, etag, resource, TimeSpan.FromTicks(retryMs * TimeSpan.TicksPerMillisecond));
        }
        return Array.AsReadOnly(results);
    }
}

/// <summary>Raw result of one batch operation. HTTP 304 denotes a conditional read; HTTP 424 denotes a failed dependency.</summary>
public sealed class CosmosTransactionalBatchResult
{
    internal CosmosTransactionalBatchResult(int status, long subStatus, double charge, string etag, BinaryData body, TimeSpan retryAfter) =>
        (Status, SubStatusCode, RequestCharge, ETag, ResourceBody, RetryAfter) = (status, subStatus, charge, etag, body, retryAfter);

    /// <summary>Raw operation status, including unknown native status values.</summary>
    public int Status { get; }
    /// <summary>Operation substatus, or zero when absent.</summary>
    public long SubStatusCode { get; }
    /// <summary>Operation request charge, or zero when absent.</summary>
    public double RequestCharge { get; }
    /// <summary>Item ETag, when present.</summary>
    public string ETag { get; }
    /// <summary>Owned raw JSON value, or null when the field was absent. An explicit JSON null is four bytes of content.</summary>
    public BinaryData ResourceBody { get; }
    /// <summary>Operation retry delay, or zero when absent.</summary>
    public TimeSpan RetryAfter { get; }
}
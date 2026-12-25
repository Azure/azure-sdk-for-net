// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace Azure.Data.Cosmos;

/// <summary>A Cosmos DB operation failed. Use <see cref="RequestFailedException.ErrorCode"/> and
/// <see cref="FromWire"/> to distinguish service responses from client-generated failures with the same status.</summary>
public class CosmosException : RequestFailedException
{
    internal CosmosException(string operation, CosmosResponse response, bool patch = false, Exception inner = null)
        : base(response.Status, $"{operation} failed: http={response.Status} sub={response.SubStatusCode} status=0x{response.Native.Status:X8}" +
            (string.IsNullOrEmpty(response.Native.Message) ? string.Empty : ": " + response.Native.Message), Classify(response, patch), inner)
    {
        Response = response;
        Data[nameof(CosmosResponse)] = response;
    }

    /// <summary>The owned response, including metadata retained by synthetic failures.</summary>
    public CosmosResponse Response { get; }
    /// <summary>Whether the failure was produced directly by the service.</summary>
    public bool FromWire => Response.Native.FromWire;
    /// <summary>The Cosmos DB substatus, or zero when absent.</summary>
    public int SubStatusCode => Response.SubStatusCode;
    /// <summary>Request units consumed by the failed request.</summary>
    public double RequestCharge => Response.RequestCharge;
    /// <summary>Service activity identifier, if present.</summary>
    public string ActivityId => Response.ActivityId;
    /// <summary>ETag returned with the failure, if present.</summary>
    public string ETag => Response.ETag;
    /// <summary>Session token returned with the failure, if present.</summary>
    public string SessionToken => Response.SessionToken;
    /// <summary>Requested retry delay, or zero when absent.</summary>
    public TimeSpan RetryAfter => Response.Native.RetryAfter;
    /// <summary>Response headers, indexed case-insensitively by wire name.</summary>
    public IReadOnlyDictionary<string, string> Headers => Response.Headers;
    /// <summary>Unparsed response body, if present.</summary>
    public BinaryData Content => Response.Content;
    /// <summary>Native request count including retries.</summary>
    public uint AttemptCount => Response.AttemptCount;
    /// <summary>Owned diagnostics for the failed operation, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Response.DiagnosticsSnapshot;
    /// <summary>Owned diagnostics JSON, if available.</summary>
    public BinaryData Diagnostics => Response.Diagnostics;
    /// <summary>The effective UUID of a tracked PATCH, if reported by the driver.</summary>
    public Guid? PatchTrackingId => Response.Native.PatchTrackingId;

    private static string Classify(CosmosResponse response, bool patch)
    {
        int sub = response.SubStatusCode;
        if (!response.Native.FromWire)
        {
            return sub switch
            {
                20003 or >= 20010 and <= 20015 => "TransportFailure",
                20008 => "ClientOperationTimeout",
                20020 or 20021 => "SerializationFailed",
                20401 or 20402 => "AuthenticationFailed",
                20310 or 20311 or 20312 => "ServiceUnavailable",
                _ when patch && response.Status == 412 => "PreconditionFailed",
                _ => "ClientError",
            };
        }
        return response.Status switch
        {
            400 => "BadRequest", 401 => "Unauthorized", 403 => "Forbidden", 404 when sub == 1002 => "SessionUnavailable",
            404 => "NotFound", 408 => "RequestTimeout", 409 => "Conflict", 410 when sub == 1002 => "PartitionKeyRangeGone",
            410 => "Gone", 412 => "PreconditionFailed", 429 => "Throttled", 503 => "ServiceUnavailable", 0 => "ClientError", _ => "ServiceError",
        };
    }
}
// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos.Interop;

internal sealed class NativeOperationException : CosmosException
{
    public NativeOperationException(string operation, int status, int httpStatusCode, string nativeMessage)
        : this(operation, new CosmosResponse(new NativeResponse(status, httpStatusCode, null, nativeMessage))) { }

    internal NativeOperationException(string operation, CosmosResponse response, bool patch = false, Exception inner = null)
        : base(operation, response, patch, inner) { }

    // The old interop property is the packed status; RequestFailedException.Status is the HTTP status.
    public new int Status => Response.Native.Status;
    public int HttpStatusCode => Response.Status;
    public string NativeMessage => Response.Native.Message;

    internal static Exception Failure(string operation, CosmosResponse response, bool cancelled, bool patch = false)
    {
        Exception error = cancelled ? new OperationCanceledException(response.Native.Message ?? $"{operation} was cancelled.") :
            new NativeOperationException(operation, response, patch);
        error.Data[nameof(CosmosResponse)] = response;
        // Existing batch and throughput accounting consume these keys. Do not lose failed request RUs
        // or the substatus/attempts while accumulating a multi-request operation.
        error.Data[nameof(CosmosFeedMetadata)] = new CosmosFeedMetadata(response);
        if (response.Native.PatchTrackingId is Guid id) error.Data[nameof(CosmosItemResponse.PatchTrackingId)] = id;
        if (response.Native.Backtrace != null) error.Data["NativeBacktrace"] = response.Native.Backtrace;
        return error;
    }
}

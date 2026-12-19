// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

/// <summary>Managed copy of a singleton completion. No field borrows the queue slot.</summary>
internal sealed class NativeResponse
{
    public NativeResponse(int status, int httpStatusCode, byte[] body, string message)
    {
        Status = status;
        HttpStatusCode = httpStatusCode;
        SubStatusCode = NativeMethods.SubStatusOf(status);
        Body = body ?? Array.Empty<byte>();
        Message = message;
    }

    public int Status { get; }
    public int HttpStatusCode { get; }
    public int SubStatusCode { get; private init; }
    public byte[] Body { get; }
    public string Message { get; }
    internal bool FromWire { get; private init; }
    internal string Backtrace { get; private init; }
    internal IReadOnlyDictionary<string, string> Headers { get; private init; } = ReadOnlyDictionary<string, string>.Empty;
    internal double RequestCharge { get; private init; }
    internal TimeSpan RetryAfter { get; private init; }
    internal string NextContinuation { get; private init; }
    internal Guid? PatchTrackingId { get; private init; }
    internal CosmosDiagnostics Diagnostics { get; private init; }

    // The rich error describes the actual failure; the packed return value can describe a wrapper rejection.
    internal static NativeResponse CopyError(int status, in NativeMethods.Error details, Func<nint, string> decode)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (details.ActivityId != 0) headers.Add("x-ms-activity-id", decode(details.ActivityId));
        if (details.SessionToken != 0) headers.Add("x-ms-session-token", decode(details.SessionToken));
        if (details.ETag != 0) headers.Add("etag", decode(details.ETag));
        if (details.RetryAfterMilliseconds >= 0) headers.Add("x-ms-retry-after-ms", details.RetryAfterMilliseconds.ToString(CultureInfo.InvariantCulture));

        return new(status, details.HttpStatusCode, null, decode(details.Message))
        {
            SubStatusCode = Math.Max(0, details.SubStatus), FromWire = details.IsFromWire == 1,
            RetryAfter = NativeMethods.Duration((ulong)Math.Max(0, details.RetryAfterMilliseconds), TimeSpan.TicksPerMillisecond),
            Backtrace = decode(details.Backtrace), Headers = new ReadOnlyDictionary<string, string>(headers),
        };
    }

    internal static NativeResponse Copy(in NativeMethods.Completion slot, Guid? trackingId,
        Func<int, string> headerName, CosmosDiagnosticsVerbosity verbosity,
        Func<nint, int, int, CosmosDiagnosticsVerbosity, CosmosDiagnostics> copyDiagnostics = null, bool includeBody = true)
    {
        Dictionary<string, string> headers = null;
        double charge = 0;
        int headerSubStatus = 0;
        TimeSpan retry = default;
        foreach (ref readonly var header in NativeFeedDecoder.Span<NativeFeedAbi.Header>(slot.Headers, slot.HeadersLength))
        {
            string name = headerName(header.Id);
            if (name == null) continue;
            var value = header.Value;
            string text = value.Kind switch
            {
                0 => Marshal.PtrToStringUTF8(value.Payload.Text),
                1 => value.Payload.Signed.ToString(CultureInfo.InvariantCulture),
                2 => value.Payload.Float.ToString("R", CultureInfo.InvariantCulture),
                3 => (byte)value.Payload.Unsigned != 0 ? "true" : "false",
                4 => value.Payload.Unsigned.ToString(CultureInfo.InvariantCulture),
                _ => null,
            };
            if (text == null) continue;
            (headers ??= new(StringComparer.OrdinalIgnoreCase))[name] = text;
            // Read only the active union member. In particular an unsigned LSN must never pass through double.
            double number = value.Kind switch { 1 => value.Payload.Signed, 2 => value.Payload.Float, 4 => value.Payload.Unsigned, _ => 0 };
            switch (header.Id)
            {
                case 2: charge = number; break;
                case 7: headerSubStatus = number is > 0 and <= int.MaxValue ? (int)number : 0; break;
                case 14:
                    retry = number >= long.MaxValue / TimeSpan.TicksPerMillisecond ? TimeSpan.MaxValue :
                        number > 0 ? TimeSpan.FromTicks((long)number * TimeSpan.TicksPerMillisecond) : TimeSpan.Zero;
                    break;
            }
        }

        bool failed = slot.Outcome != NativeMethods.CompletionOutcomeOk;
        int http = failed && slot.HttpStatusCode == 0 ? NativeMethods.HttpStatusOf(slot.Status) : slot.HttpStatusCode;
        int packedSub = NativeMethods.SubStatusOf(slot.Status);
        int sub = failed && packedSub != 0 ? packedSub : headerSubStatus;
        CosmosDiagnostics diagnostics = null;
        if (slot.Diagnostics != 0)
        {
            // Diagnostics are optional. Even an unavailable accessor must not turn a committed write
            // into a failed write, replace a cancellation, or hide the original service error.
            try { diagnostics = (copyDiagnostics ?? NativeDiagnostics.Copy)(slot.Diagnostics, http, sub, verbosity); }
            catch (Exception) { }
        }
        return new(slot.Status, http, includeBody || failed ? NativeFeedDecoder.Span<byte>(slot.Body, slot.BodyLength).ToArray() : null, Marshal.PtrToStringUTF8(slot.Message))
        {
            FromWire = slot.IsFromWire == 1, SubStatusCode = sub, RequestCharge = charge, RetryAfter = retry,
            Headers = headers == null ? ReadOnlyDictionary<string, string>.Empty : new ReadOnlyDictionary<string, string>(headers),
            NextContinuation = Marshal.PtrToStringUTF8(slot.NextContinuation), Backtrace = Marshal.PtrToStringUTF8(slot.Backtrace),
            PatchTrackingId = trackingId, Diagnostics = diagnostics,
        };
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text;
using System.Text.Json;
using View = Azure.Data.Cosmos.Interop.NativeMethods.StringView;

namespace Azure.Data.Cosmos.Interop;

internal sealed record NativeFeedPage(BinaryData[] Items, CosmosFeedMetadata Metadata, bool End = false);

internal static unsafe class NativeFeedDecoder
{
    internal static void CheckLayout(nint record)
    {
        var c = (NativeFeedAbi.CursorCompletion*)record;
        if (c == null || c->Version != 1 || c->Size < sizeof(NativeFeedAbi.CursorCompletion))
            throw new InvalidOperationException("Unsupported native cursor completion layout.");
    }

    internal static ReadOnlySpan<T> Span<T>(nint ptr, nuint count) where T : unmanaged
    {
        if (count != 0 && ptr == 0 || count > (nuint)(int.MaxValue / sizeof(T))) throw new FormatException("Invalid native feed buffer.");
        return new ReadOnlySpan<T>((void*)ptr, (int)count);
    }

    internal static string Text(View view) => Encoding.UTF8.GetString(Span<byte>(view.Data, view.Length));
    private static BinaryData Copy(nint ptr, nuint length) => BinaryData.FromBytes(Span<byte>(ptr, length).ToArray());

    internal static void ThrowStatus(int status, string action)
    {
        if (status != 0) throw new NativeOperationException(action, status, NativeMethods.HttpStatusOf(status), null);
    }

    internal static CosmosFeedMetadata Metadata(in NativeMethods.Completion c, CosmosDiagnosticsVerbosity verbosity,
        Func<nint, int, int, CosmosDiagnosticsVerbosity, CosmosDiagnostics> copyDiagnostics = null)
    {
        // Successful page bodies are decoded separately according to their cursor body kind.
        var response = new CosmosResponse(NativeResponse.Copy(c, null, NativeItemCompletion.HeaderName, verbosity, copyDiagnostics, includeBody: false));
        if (c.Outcome != NativeMethods.CompletionOutcomeOk)
            throw NativeOperationException.Failure("Feed operation", response, c.Outcome == NativeMethods.CompletionOutcomeCancelled);
        return new CosmosFeedMetadata(response);
    }

    internal static NativeFeedPage Page(nint record, string envelope, bool changeFeed, CosmosDiagnosticsVerbosity verbosity = default,
        Func<nint, int, int, CosmosDiagnosticsVerbosity, CosmosDiagnostics> copyDiagnostics = null)
    {
        CheckLayout(record);
        var c = (NativeFeedAbi.CursorCompletion*)record;
        CosmosFeedMetadata metadata = Metadata(c->Common, verbosity, copyDiagnostics);
        try { return DecodePage(c, envelope, changeFeed, metadata); }
        catch (Exception ex) { ex.Data[nameof(CosmosFeedMetadata)] = metadata; throw; }
    }

    private static NativeFeedPage DecodePage(NativeFeedAbi.CursorCompletion* c, string envelope, bool changeFeed, CosmosFeedMetadata metadata)
    {
        bool empty = c->ItemCount == 0 && c->Common.BodyLength == 0;
        if (!changeFeed && c->Result == 4 && c->BodyKind == 0 && empty)
            return new NativeFeedPage(Array.Empty<BinaryData>(), metadata, true);
        if (c->Result != 2) throw new FormatException("Expected a native feed page.");
        BinaryData[] items;
        switch (c->BodyKind)
        {
            case 0 when changeFeed && empty:
            case 1 when changeFeed && empty:
                items = Array.Empty<BinaryData>();
                break;
            case 1:
                items = Envelope(Copy(c->Common.Body, c->Common.BodyLength), envelope);
                break;
            case 2:
                ReadOnlySpan<View> views = Span<View>(c->Items, c->ItemCount);
                items = new BinaryData[views.Length];
                for (int i = 0; i < items.Length; i++) items[i] = Copy(views[i].Data, views[i].Length);
                break;
            default: throw new FormatException("Unexpected native feed body kind.");
        }
        return new NativeFeedPage(items, metadata);
    }

    internal static BinaryData[] Envelope(BinaryData body, string field)
    {
        using JsonDocument doc = JsonDocument.Parse(body.ToMemory());
        if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty(field, out JsonElement array) || array.ValueKind != JsonValueKind.Array)
            throw new JsonException($"Feed response has no {field} array.");
        var items = new BinaryData[array.GetArrayLength()];
        int i = 0;
        foreach (JsonElement item in array.EnumerateArray()) items[i++] = BinaryData.FromString(item.GetRawText());
        return items;
    }

    internal static CosmosFeedRange Range(in NativeFeedAbi.Range range)
    {
        if (range.Min.Data == 0 || range.Max.Data == 0) throw new FormatException("Missing EPK bound.");
        return new CosmosFeedRange(Text(range.Min), Text(range.Max));
    }

    internal static CosmosFeedPage<CosmosFeedRange> Discovery(nint record, CosmosDiagnosticsVerbosity verbosity)
    {
        CosmosFeedMetadata metadata = Metadata(*(NativeMethods.Completion*)record, verbosity);
        var list = (NativeFeedAbi.RangeList*)NativeFeedAbi.Ranges(record);
        if (list == null) throw new FormatException("Discovery returned no feed range list.");
        var ranges = Span<NativeFeedAbi.Range>(list->Ranges, list->Count);
        var result = new CosmosFeedRange[ranges.Length];
        for (int i = 0; i < result.Length; i++) result[i] = Range(ranges[i]);
        return new CosmosFeedPage<CosmosFeedRange>(result, metadata);
    }

    internal static (BinaryData Body, CosmosFeedMetadata Metadata) ContainerMetadata(nint record, CosmosDiagnosticsVerbosity verbosity)
    {
        var c = (NativeMethods.Completion*)record;
        var metadata = Metadata(c[0], verbosity);
        return (Copy(c->Body, c->BodyLength), metadata);
    }
}
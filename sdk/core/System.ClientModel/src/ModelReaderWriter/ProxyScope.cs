// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;

namespace System.ClientModel.Primitives;

// Tracks the proxy calls running on the current thread. Proxies read and write synchronously, so keeping
// this state per thread instead of on ModelReaderWriterOptions lets every serializer receive the caller's
// options instance, which concurrent operations may share and which may be a derived options type.
internal readonly struct ProxyScope : IDisposable
{
    [ThreadStatic]
    private static List<Frame>? t_frames;

    private readonly List<Frame> _frames;

    private ProxyScope(List<Frame> frames) => _frames = frames;

    // Returns the model of the innermost proxy call running with the options on this thread.
    internal static object? GetProxiedModel(ModelReaderWriterOptions options)
    {
        List<Frame>? frames = t_frames;
        if (frames is not null)
        {
            for (int i = frames.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(frames[i].Options, options))
                {
                    return frames[i].Model;
                }
            }
        }
        return null;
    }

    internal static ProxyScope EnterWrite(ModelReaderWriterOptions options, IPersistableModelProxy proxy, object model)
    {
        List<Frame> frames = t_frames ??= [];
        foreach (Frame frame in frames)
        {
            if (frame.IsWrite && frame.IsFor(options, proxy) && IsSameModel(frame.Model, model))
            {
                throw new InvalidOperationException(
                    "A proxy cannot reenter ModelReaderWriter with the model it is writing. Invoke the original model's writer directly for pass-through.");
            }
        }
        frames.Add(new Frame(options, proxy, model, isWrite: true, data: default, hasData: false));
        return new ProxyScope(frames);
    }

    // Makes the model available through ProxiedModel without registering a write or a payload read that the
    // re-entry guard checks; used for format queries and for reads that don't have the payload as BinaryData.
    internal static ProxyScope Enter(ModelReaderWriterOptions options, IPersistableModelProxy proxy, object? model)
    {
        List<Frame> frames = t_frames ??= [];
        frames.Add(new Frame(options, proxy, model, isWrite: false, data: default, hasData: false));
        return new ProxyScope(frames);
    }

    internal static ProxyScope EnterRead(ModelReaderWriterOptions options, IPersistableModelProxy proxy, object? model, ReadOnlyMemory<byte> data)
    {
        List<Frame> frames = t_frames ??= [];
        foreach (Frame frame in frames)
        {
            if (frame.HasData && frame.IsFor(options, proxy) && IsSamePayload(frame.Data, data))
            {
                throw new InvalidOperationException(
                    "A proxy cannot reenter ModelReaderWriter with the payload it is reading. Invoke the original model's reader directly for pass-through.");
            }
        }
        frames.Add(new Frame(options, proxy, model, isWrite: false, data, hasData: true));
        return new ProxyScope(frames);
    }

    public void Dispose() => _frames.RemoveAt(_frames.Count - 1);

    // Value-type models are boxed separately for each call, so they are compared by value.
    private static bool IsSameModel(object? active, object model)
        => ReferenceEquals(active, model) || (active is ValueType && active.Equals(model));

    // The same proxy reading the same bytes with the same options would repeat the call indefinitely.
    private static bool IsSamePayload(ReadOnlyMemory<byte> active, ReadOnlyMemory<byte> data)
        => active.Equals(data) || active.Span.SequenceEqual(data.Span);

    private readonly struct Frame
    {
        internal Frame(ModelReaderWriterOptions options, IPersistableModelProxy proxy, object? model, bool isWrite, ReadOnlyMemory<byte> data, bool hasData)
        {
            Options = options;
            Proxy = proxy;
            Model = model;
            IsWrite = isWrite;
            Data = data;
            HasData = hasData;
        }

        internal ModelReaderWriterOptions Options { get; }
        internal IPersistableModelProxy Proxy { get; }
        internal object? Model { get; }
        internal bool IsWrite { get; }
        internal ReadOnlyMemory<byte> Data { get; }
        internal bool HasData { get; }

        internal bool IsFor(ModelReaderWriterOptions options, IPersistableModelProxy proxy)
            => ReferenceEquals(Options, options) && ReferenceEquals(Proxy, proxy);
    }
}

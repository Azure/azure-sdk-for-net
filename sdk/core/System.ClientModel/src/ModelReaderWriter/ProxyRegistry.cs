// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;

namespace System.ClientModel.Primitives;

// Immutable set of proxy registrations. Adding a proxy creates a new registry, so an operation reads one snapshot
// that can't change while it's in use, and proxies can be added while other threads use the same options.
internal sealed class ProxyRegistry
{
    internal static readonly ProxyRegistry Empty = new([], new Dictionary<Type, ProxyEntry[]>());

    // All entries in the order they were added, and the same entries grouped by the model type they're registered for.
    private readonly ProxyEntry[] _entries;
    private readonly Dictionary<Type, ProxyEntry[]> _entriesByModelType;

    private ProxyRegistry(ProxyEntry[] entries, Dictionary<Type, ProxyEntry[]> entriesByModelType)
    {
        _entries = entries;
        _entriesByModelType = entriesByModelType;
    }

    internal bool IsEmpty => _entries.Length == 0;

    internal ProxyRegistry Add(ProxyEntry entry) => AddRange([entry]);

    internal ProxyRegistry AddRange(ProxyRegistry other) => other.IsEmpty ? this : AddRange(other._entries);

    private ProxyRegistry AddRange(ProxyEntry[] added)
    {
        var entries = new ProxyEntry[_entries.Length + added.Length];
        _entries.CopyTo(entries, 0);
        added.CopyTo(entries, _entries.Length);

        var entriesByModelType = new Dictionary<Type, ProxyEntry[]>(_entriesByModelType);
        foreach (ProxyEntry entry in added)
        {
            entriesByModelType[entry.ModelType] = entriesByModelType.TryGetValue(entry.ModelType, out ProxyEntry[]? existing)
                ? Append(existing, entry)
                : [entry];
        }
        return new ProxyRegistry(entries, entriesByModelType);
    }

    // Walks the model type and then each base class, so a registration for a base type applies to derived models
    // without reflection-based type discovery. Type.BaseType is preserved under trimming and NativeAOT.
    internal ProxyCandidates GetCandidates(Type type) => new(_entriesByModelType, type);

    private static ProxyEntry[] Append(ProxyEntry[] entries, ProxyEntry entry)
    {
        var result = new ProxyEntry[entries.Length + 1];
        entries.CopyTo(result, 0);
        result[entries.Length] = entry;
        return result;
    }

    internal struct ProxyCandidates
    {
        private readonly Dictionary<Type, ProxyEntry[]> _entriesByModelType;
        private Type? _next;
        private ProxyEntry[]? _entries;
        private int _index;

        internal ProxyCandidates(Dictionary<Type, ProxyEntry[]> entriesByModelType, Type type)
        {
            _entriesByModelType = entriesByModelType;
            _next = entriesByModelType.Count == 0 ? null : type;
            _entries = null;
            _index = 0;
            Current = null!;
        }

        public readonly ProxyCandidates GetEnumerator() => this;

        public ProxyEntry Current { get; private set; }

        public bool MoveNext()
        {
            while (true)
            {
                if (_entries is not null && _index < _entries.Length)
                {
                    Current = _entries[_index++];
                    return true;
                }
                if (_next is null)
                {
                    return false;
                }
                _entriesByModelType.TryGetValue(_next, out _entries);
                _index = 0;
                _next = _next.BaseType;
            }
        }
    }
}

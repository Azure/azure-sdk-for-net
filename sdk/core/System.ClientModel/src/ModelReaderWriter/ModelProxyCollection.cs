// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Internal;
using System.Collections;
using System.Collections.Generic;

#pragma warning disable SCME0007 // Type is for evaluation purposes only and is subject to change or removal in future updates.

namespace System.ClientModel.Primitives;

// Registration list exposed by options types. It becomes read-only when its owner freezes and
// notifies the owner of changes so derived lookup structures can be rebuilt.
internal sealed class ModelProxyCollection : IList<PersistableModelProxy>
{
    private readonly List<PersistableModelProxy> _items;
    private readonly string _frozenMessage;
    private readonly Action? _changed;
    private bool _frozen;

    internal ModelProxyCollection(string frozenMessage, Action? changed = null, IEnumerable<PersistableModelProxy>? items = null, bool frozen = false)
    {
        _items = items is null ? [] : new List<PersistableModelProxy>(items);
        _frozenMessage = frozenMessage;
        _changed = changed;
        _frozen = frozen;
    }

    internal void Freeze() => _frozen = true;

    public PersistableModelProxy this[int index]
    {
        get => _items[index];
        set
        {
            AssertNotFrozen();
            Argument.AssertNotNull(value, nameof(value));
            _items[index] = value;
            _changed?.Invoke();
        }
    }

    public int Count => _items.Count;

    public bool IsReadOnly => _frozen;

    public void Add(PersistableModelProxy item)
    {
        AssertNotFrozen();
        Argument.AssertNotNull(item, nameof(item));
        _items.Add(item);
        _changed?.Invoke();
    }

    public void Clear()
    {
        AssertNotFrozen();
        _items.Clear();
        _changed?.Invoke();
    }

    public bool Contains(PersistableModelProxy item) => _items.Contains(item);

    public void CopyTo(PersistableModelProxy[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

    public IEnumerator<PersistableModelProxy> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int IndexOf(PersistableModelProxy item) => _items.IndexOf(item);

    public void Insert(int index, PersistableModelProxy item)
    {
        AssertNotFrozen();
        Argument.AssertNotNull(item, nameof(item));
        _items.Insert(index, item);
        _changed?.Invoke();
    }

    public bool Remove(PersistableModelProxy item)
    {
        AssertNotFrozen();
        bool removed = _items.Remove(item);
        if (removed)
        {
            _changed?.Invoke();
        }
        return removed;
    }

    public void RemoveAt(int index)
    {
        AssertNotFrozen();
        _items.RemoveAt(index);
        _changed?.Invoke();
    }

    private void AssertNotFrozen()
    {
        if (_frozen)
        {
            throw new InvalidOperationException(_frozenMessage);
        }
    }
}

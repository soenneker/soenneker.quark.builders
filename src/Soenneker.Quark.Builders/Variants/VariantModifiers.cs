using System;
using System.Collections;
using System.Collections.Generic;

namespace Soenneker.Quark;

// Keep two modifiers inline. Only longer chains need an array for the second and later entries.
internal struct VariantModifiers : IReadOnlyList<string>
{
    internal string? CachedClass;
    internal string First { get; private set; }
    private object? _tail;
    public int Count { get; private set; }
    internal bool Important { get; private set; }

    internal void MarkImportant()
    {
        if (Important)
            return;

        Important = true;
        CachedClass = null;
    }

    internal void Add(string modifier)
    {
        CachedClass = null;
        if (Count == 0)
            First = modifier;
        else if (Count == 1)
            _tail = modifier;
        else if (Count == 2)
        {
            var tail = new string[3];
            tail[0] = (string)_tail!;
            tail[1] = modifier;
            _tail = tail;
        }
        else
        {
            var tail = (string[])_tail!;
            if (Count - 1 == tail.Length)
            {
                Array.Resize(ref tail, checked(tail.Length * 2 + 1));
                _tail = tail;
            }
            tail[Count - 1] = modifier;
        }

        Count++;
    }

    public readonly string this[int index]
    {
        get
        {
            if ((uint)index >= (uint)Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (index == 0)
                return First;

            return Count == 2 ? (string)_tail! : ((string[])_tail!)[index - 1];
        }
    }

    public IEnumerator<string> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

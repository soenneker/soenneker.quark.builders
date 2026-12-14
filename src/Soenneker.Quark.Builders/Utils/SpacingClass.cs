using System;
using System.Runtime.CompilerServices;

namespace Soenneker.Quark;

internal static class SpacingClass
{
    // Keep the small set of frequently repeated scale/side combinations local to each rendering thread.
    [ThreadStatic] private static (string Value, ElementSideEnum Side, string Result)[]? _recent;

    internal static string ForSide(string value, ElementSideEnum side, int offset)
    {
        if (ReferenceEquals(side, ElementSideEnum.All)) return value;

        var recent = _recent ??= new (string, ElementSideEnum, string)[64];
        ref var entry = ref recent[(RuntimeHelpers.GetHashCode(value) ^ RuntimeHelpers.GetHashCode(side)) & 63];
        if (ReferenceEquals(value, entry.Value) && ReferenceEquals(side, entry.Side)) return entry.Result;

        string result = string.Concat(value.AsSpan(0, offset), side.Value, value.AsSpan(offset));
        entry = (value, side, result);
        return result;
    }
}

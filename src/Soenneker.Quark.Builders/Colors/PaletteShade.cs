using System;
using System.Runtime.CompilerServices;

namespace Soenneker.Quark;

internal static class PaletteShade
{
    // Only the built-in palette and shade names reach this cache. Share it across builder types.
    [ThreadStatic] private static (string Palette, string Shade, string Token)[]? _recent;

    internal static string Get(string palette, string shade)
    {
        var recent = _recent ??= new (string, string, string)[64];
        ref var entry = ref recent[(RuntimeHelpers.GetHashCode(palette) ^ RuntimeHelpers.GetHashCode(shade)) & 63];
        if (ReferenceEquals(palette, entry.Palette) && ReferenceEquals(shade, entry.Shade))
            return entry.Token;

        string token = string.Concat(palette, "-", shade);
        entry = (palette, shade, token);
        return token;
    }
}

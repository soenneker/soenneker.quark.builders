using System;

namespace Soenneker.Quark;

internal static class UtilityToken
{
    internal static string ArbitraryProperty(string property, string value) => $"[{property}:{value}]";

    internal static string WithPrefix(string value, string prefix) =>
        prefix + value;

    internal static string WithSignedPrefix(string value, string prefix) =>
        value.StartsWith('-')
            ? string.Concat("-", prefix, value.AsSpan(1))
            : WithPrefix(value, prefix);
}

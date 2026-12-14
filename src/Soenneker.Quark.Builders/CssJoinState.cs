using System;

namespace Soenneker.Quark;

internal readonly ref struct CssJoinState<TBuilder>(string first, ReadOnlySpan<CssValue<TBuilder>> values)
    where TBuilder : class, ICssBuilder
{
    internal readonly string First = first;
    internal readonly ReadOnlySpan<CssValue<TBuilder>> Values = values;
}

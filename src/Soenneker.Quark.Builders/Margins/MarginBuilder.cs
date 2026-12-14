using System;

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Soenneker.Utils.PooledStringBuilders;

namespace Soenneker.Quark;

/// <summary>
/// Simplified margin builder with fluent API for chaining margin rules.
/// </summary>
[TailwindPrefix("m-", Responsive = true)]
public sealed class MarginBuilder : CssBuilderBase<MarginBuilder>
{
    /// <summary>Selects the logical block start side.</summary>
    public MarginBuilder FromBlockStart => AddRule(ElementSideEnum.BlockStart);

    /// <summary>Selects the logical block end side.</summary>
    public MarginBuilder FromBlockEnd => AddRule(ElementSideEnum.BlockEnd);


    private RuleList<UtilityRule> _rules;
    private ElementSideEnum? _pendingSide;

    internal MarginBuilder()
    {
    }

    internal MarginBuilder(string size, BreakpointType? breakpoint = null)
    {
        _rules.Add(new UtilityRule(size, breakpoint));
    }

    internal MarginBuilder(ElementSideEnum side)
    {
        _pendingSide = side;
    }

    internal MarginBuilder(List<UtilityRule> rules)
    {
        if (rules is { Count: > 0 })
            _rules.AddRange(rules);
    }

	/// <summary>
	/// Applies margin from the top side.
	/// </summary>
    public MarginBuilder FromTop => AddRule(ElementSideEnum.Top);
	/// <summary>
	/// Applies margin from the right side.
	/// </summary>
    public MarginBuilder FromRight => AddRule(ElementSideEnum.Right);
	/// <summary>
	/// Applies margin from the bottom side.
	/// </summary>
    public MarginBuilder FromBottom => AddRule(ElementSideEnum.Bottom);
	/// <summary>
	/// Applies margin from the left side.
	/// </summary>
    public MarginBuilder FromLeft => AddRule(ElementSideEnum.Left);
	/// <summary>
	/// Applies margin on the horizontal axis (left and right).
	/// </summary>
    public MarginBuilder OnX => AddRule(ElementSideEnum.Horizontal);
	/// <summary>
	/// Applies margin on the vertical axis (top and bottom).
	/// </summary>
    public MarginBuilder OnY => AddRule(ElementSideEnum.Vertical);
	/// <summary>
	/// Applies margin on all sides.
	/// </summary>
    public MarginBuilder OnAll => AddRule(ElementSideEnum.All);
	/// <summary>
	/// Applies margin from the inline start.
	/// </summary>
    public MarginBuilder FromStart => AddRule(ElementSideEnum.InlineStart);
	/// <summary>
	/// Applies margin from the inline end.
	/// </summary>
    public MarginBuilder FromEnd => AddRule(ElementSideEnum.InlineEnd);

	/// <summary>
	/// Sets the margin to auto.
	/// </summary>
    public MarginBuilder Auto => ChainWithSize(MarginScaleEnum.AutoValue);

    /// <summary>
    /// Spacing/sizing scale step `0` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 0` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is0 => ChainWithSize(MarginScaleEnum.Is0Value);
    /// <summary>
    /// Gets or sets is0 5.
    /// </summary>
    public MarginBuilder Is0_5 => ChainWithSize(MarginScaleEnum.Is0_5Value);
    /// <summary>
    /// Spacing/sizing scale step `1` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 1` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is1 => ChainWithSize(MarginScaleEnum.Is1Value);
    /// <summary>
    /// Gets or sets is1 5.
    /// </summary>
    public MarginBuilder Is1_5 => ChainWithSize(MarginScaleEnum.Is1_5Value);
    /// <summary>
    /// Spacing/sizing scale step `2` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 2` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is2 => ChainWithSize(MarginScaleEnum.Is2Value);
    /// <summary>
    /// Spacing/sizing scale step `3` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 3` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is3 => ChainWithSize(MarginScaleEnum.Is3Value);
    /// <summary>
    /// Gets or sets is3 5.
    /// </summary>
    public MarginBuilder Is3_5 => ChainWithSize(MarginScaleEnum.Is3_5Value);
    /// <summary>
    /// Spacing/sizing scale step `4` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 4` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is4 => ChainWithSize(MarginScaleEnum.Is4Value);
    /// <summary>
    /// Spacing/sizing scale step `5` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 5` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is5 => ChainWithSize(MarginScaleEnum.Is5Value);
    /// <summary>
    /// Gets or sets is6.
    /// </summary>
    public MarginBuilder Is6 => ChainWithSize(MarginScaleEnum.Is6Value);
    /// <summary>
    /// Spacing/sizing scale step `8` — uses Tailwind’s default spacing scale (each step is typically `0.25rem × 8` for integer spacing utilities unless overridden).
    /// </summary>
    public MarginBuilder Is8 => ChainWithSize(MarginScaleEnum.Is8Value);
    /// <summary>
    /// Gets or sets is12.
    /// </summary>
    public MarginBuilder Is12 => ChainWithSize(MarginScaleEnum.Is12Value);
    /// <summary>
    /// Gets or sets negative1.
    /// </summary>
    public MarginBuilder Negative1 => ChainWithSize(MarginScaleEnum.Negative1Value);
    /// <summary>
    /// Gets or sets negative2.
    /// </summary>
    public MarginBuilder Negative2 => ChainWithSize(MarginScaleEnum.Negative2Value);

	/// <summary>
	/// Sets the margin size from an arbitrary Tailwind spacing token.
	/// </summary>
	/// <param name="value">Arbitrary utility value to append without predefined validation.</param>
	/// <returns>The same builder instance, so additional classes or variants can be chained.</returns>
    public MarginBuilder Token(string value)
    {
        string? side = _pendingSide?.Value;
        string token = value.StartsWith('-')
            ? string.Concat("-m", side, "-", value.AsSpan(1))
            : string.Concat("m", side, "-", value);
        _pendingSide = null;
        _rules.Add(new UtilityRule(token, null, ConsumePendingModifierChain()));
        return this;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MarginBuilder AddRule(ElementSideEnum side)
    {
        _pendingSide = side;
        return this;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MarginBuilder ChainWithSize(string size)
    {
        ElementSideEnum side = _pendingSide ?? ElementSideEnum.All;
        _pendingSide = null;
        _rules.Add(new UtilityRule(CreateSideClass(size, side), null, ConsumePendingModifierChain()));
        return this;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MarginBuilder ChainWithSize(MarginScaleEnum scale)
    {
        ElementSideEnum side = _pendingSide ?? ElementSideEnum.All;
        _pendingSide = null;
        _rules.Add(new UtilityRule(CreateSideClass(scale.Value, side), null, ConsumePendingModifierChain()));
        return this;
    }

    public override string ToClass() => _rules.CachedClass ??= BuildClass();

    private string BuildClass()
    {
        if (_rules.Count == 0)
            return string.Empty;
        if (_rules.Count == 1)
        {
            UtilityRule rule = _rules[0];
            return ClassWriter.Render(rule.Value, BreakpointUtil.GetBreakpointToken(rule.Breakpoint), rule.ModifierChain);
        }

        var writer = new ClassWriter();
        try
        {
            for (var i = 0; i < _rules.Count; i++)
            {
                UtilityRule rule = _rules[i];
                writer.Add(rule.Value, BreakpointUtil.GetBreakpointToken(rule.Breakpoint), rule.ModifierChain);
            }
            return writer.ToString();
        }
        finally
        {
            writer.Dispose();
        }
    }


    private static string CreateSideClass(string value, ElementSideEnum side) =>
        SpacingClass.ForSide(value, side, value[0] == '-' ? 2 : 1);
}

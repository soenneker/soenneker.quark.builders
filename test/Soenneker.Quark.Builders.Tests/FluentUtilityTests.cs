using AwesomeAssertions;

namespace Soenneker.Quark.Builders.Tests;

public sealed class FluentUtilityTests
{

    [Test]
    public void Width_size_and_list_modifiers_bind_to_the_next_value()
    {
        MinWidth.Is0.OnMd.Token("[20ch]").IsFull.ToClass().Should().Be("min-w-0 md:min-w-[20ch] min-w-full");
        Size.OnMd.Is4.OnHover.Token("[3rem]").IsFull.ToClass().Should().Be("md:size-4 hover:size-[3rem] size-full");
        ListStyleType.OnMd.Disc.OnHover.Circle.None.ToClass().Should().Be("md:list-disc hover:list-[circle] list-none");
    }

    [Test]
    public void Overflow_axes_and_modifiers_apply_to_individual_rules()
    {
        Overflow.X.Hidden.OnMd.Y.Auto.Clip.ToClass().Should().Be("overflow-x-hidden md:overflow-y-auto overflow-clip");
        Overflow.OnLg.X.Scroll.OnHover.Visible.ToClass().Should().Be("lg:overflow-x-scroll hover:overflow-visible");
    }

    [Test]
    public void Pending_axis_does_not_rewrite_previous_or_cached_output()
    {
        var builder = Overflow.Hidden;
        builder.ToClass().Should().Be("overflow-hidden");
        _ = builder.X;
        builder.ToClass().Should().Be("overflow-hidden");
        builder.Auto.ToClass().Should().Be("overflow-hidden overflow-x-auto");
    }

    [Test]
    public void Rendering_then_appending_refreshes_each_utility_cache()
    {
        var size = Size.Is4;
        size.ToClass().Should().Be("size-4");
        size.OnMd.Is6.ToClass().Should().Be("size-4 md:size-6");
        var width = MinWidth.Is0;
        width.ToClass().Should().Be("min-w-0");
        width.OnMd.IsFull.ToClass().Should().Be("min-w-0 md:min-w-full");
        var list = ListStyleType.Disc;
        list.ToClass().Should().Be("list-disc");
        list.OnMd.Decimal.ToClass().Should().Be("list-disc md:list-decimal");
    }

    [Test]
    public void Variants_preserve_order_when_the_source_and_chain_change_after_rendering()
    {
        var source = Size.Is4;
        var variants = Variant.Of(source).Dark;
        variants.ToClass().Should().Be("dark:size-4");
        variants.Hover.ToClass().Should().Be("dark:hover:size-4");
        variants.Important.ToClass().Should().Be("dark:hover:size-4!");
        source.Is6.ToClass().Should().Be("size-4 size-6");
        variants.ToClass().Should().Be("dark:hover:size-4 dark:hover:size-6!");
        variants.Focus.ToClass().Should().Be("dark:hover:focus:size-4 dark:hover:focus:size-6!");
        variants.Modifiers("a", " ", "b", "c", "d").ToClass().Should()
            .Be("dark:hover:focus:a:b:c:d:size-4 dark:hover:focus:a:b:c:d:size-6!");
    }

    [Test]
    public void Variant_groups_keep_unicode_whitespace_and_empty_modifier_semantics()
    {
        Variant.Of(Width.Token("a\u2003b")).Dark.Hover.ToClass().Should().Be("dark:hover:w-a dark:hover:b");
        Variant.Of(Width.Is4).Custom("").Hover.ToClass().Should().Be("hover:w-4");
        Variant.Of(Width.Is4).Dark.Custom("").ToClass().Should().Be("dark:w-4");
        Variant.Of(Width.Token("4!")).Dark.Hover.Important.ToClass().Should().Be("dark:hover:w-4!");
        Size.Is4.OnHover.Token("a\u00a0b").ToClass().Should().Be("size-4 hover:size-a hover:b");
    }

    [Test]
    public void Palette_shades_can_be_reused_across_builders_without_sharing_opacity_or_modifiers()
    {
        BackgroundColor.WithOpacity(50).Blue.Is500.ToClass().Should().Be("bg-blue-500/50");
        RingColor.Blue.Is500.ToClass().Should().Be("ring-blue-500");
        BackgroundColor.Blue.Is500.ToClass().Should().Be("bg-blue-500");
        BackgroundColor.OnHover.Blue.Is950.ToClass().Should().Be("hover:bg-blue-950");
    }

    [Test]
    public void Three_plain_rules_render_directly_and_survive_a_later_decorated_rule()
    {
        var builder = Size.Is4.Is6.IsFull;
        builder.ToClass().Should().Be("size-4 size-6 size-full");
        builder.OnHover.Is4.ToClass().Should().Be("size-4 size-6 size-full hover:size-4");
    }
}

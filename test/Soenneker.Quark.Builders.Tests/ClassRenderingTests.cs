using AwesomeAssertions;

namespace Soenneker.Quark.Builders.Tests;

public sealed class ClassRenderingTests
{
    [Test]
    public void Responsive_rules_keep_their_prefixes_when_switching_to_pooled_storage()
    {
        var width = Width.OnMd.Is4.OnHover.IsFull;
        width.ToClass().Should().Be("md:w-4 hover:w-full");
        width.OnFocus.Is4.ToClass().Should().Be("md:w-4 hover:w-full focus:w-4");
        width.OnLg.IsFull.ToClass().Should().Be("md:w-4 hover:w-full focus:w-4 lg:w-full");
        width.OnFocus.IsFull.ToClass().Should().Be("md:w-4 hover:w-full focus:w-4 lg:w-full focus:w-full");
    }

    [Test]
    public void Modified_groups_prefix_each_token()
    {
        Width.OnHover.Token("a  b").OnMd.Is4.ToClass().Should().Be("hover:w-a hover:b md:w-4");
    }

    [Test]
    public void Important_marks_the_last_token_once_before_trailing_whitespace()
    {
        Variant.Of(Width.Token("a  b \t")).Dark.Hover.Important.ToClass().Should().Be("dark:hover:w-a dark:hover:b!");
        Variant.Of(Width.Token("a  b! ")).Dark.Hover.Important.ToClass().Should().Be("dark:hover:w-a dark:hover:b!");
    }
}

using Xunit;

namespace TUI.Tests;

public class BoxTests
{
    [Fact]
    public void Draw_OneLine_DrawsBorderAroundIt()
    {
        var box = Box.Draw("Hi");

        Assert.Equal("╭──╮\n│Hi│\n╰──╯", box);
    }

    [Fact]
    public void Draw_TwoLinesOfDifferentLength_PadsShorterLineToLongest()
    {
        var box = Box.Draw("Hi\nthere");

        Assert.Equal("╭─────╮\n│Hi   │\n│there│\n╰─────╯", box);
    }

    [Fact]
    public void Draw_TextWithWindowsLineEndings_DrawsSameBoxAsWithUnixLineEndings()
    {
        var box = Box.Draw("Hi\r\nthere");

        Assert.Equal("╭─────╮\n│Hi   │\n│there│\n╰─────╯", box);
    }

    [Fact]
    public void Draw_EmptyText_DrawsEmptyBox()
    {
        var box = Box.Draw("");

        Assert.Equal("╭╮\n││\n╰╯", box);
    }

    [Fact]
    public void Draw_WithShortTitle_PutsTitleInTopBorder()
    {
        var box = Box.Draw("Hello world", "Hi");

        Assert.Equal("╭─ Hi ──────╮\n│Hello world│\n╰───────────╯", box);
    }

    [Fact]
    public void Draw_TitleLongerThanText_WidensBoxToFitTitle()
    {
        var box = Box.Draw("Hi", "Hello");

        Assert.Equal("╭─ Hello ─╮\n│Hi       │\n╰─────────╯", box);
    }
}

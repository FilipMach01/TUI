using Xunit;

namespace TUI.Tests;

public class LayoutTests
{
    [Fact]
    public void SideBySide_TwoBlocksOfSameSize_PutsThemNextToEachOtherWithOneSpace()
    {
        var result = Layout.SideBySide(["ab\ncd", "ef\ngh"]);

        Assert.Equal("ab ef\ncd gh", result);
    }

    [Fact]
    public void SideBySide_FirstBlockHasLinesOfDifferentLength_PadsLinesToTheBlockWidth()
    {
        var result = Layout.SideBySide(["a\nbb", "c\nd"]);

        Assert.Equal("a  c\nbb d", result);
    }

    [Fact]
    public void SideBySide_SecondBlockIsShorter_FillsMissingLinesWithSpaces()
    {
        var result = Layout.SideBySide(["ab\ncd", "e"]);

        Assert.Equal("ab e\ncd  ", result);
    }
}

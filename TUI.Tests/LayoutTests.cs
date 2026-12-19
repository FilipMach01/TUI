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
}

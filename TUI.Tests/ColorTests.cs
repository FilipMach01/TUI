using Xunit;

namespace TUI.Tests;

public class ColorTests
{
    [Fact]
    public void Red_PlainText_WrapsTextInRedAnsiCodes()
    {
        string result = Color.Red("Hi");

        Assert.Equal("\u001b[31mHi\u001b[0m", result);
    }

    [Fact]
    public void Green_PlainText_WrapsTextInGreenAnsiCodes()
    {
        string result = Color.Green("Hi");

        Assert.Equal("\u001b[32mHi\u001b[0m", result);
    }
}

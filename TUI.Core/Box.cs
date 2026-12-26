namespace TUI;

public static class Box
{
    private static string Repeat(char c, int i)
    {
        return new string(c, i);
    }

    private static string DrawBox(string text, string? title)
    {
        string titleSegment = title == null ? "" : "─ " + title + " ";
        int titleLength = titleSegment.Length;
        int minimumWidth = titleLength + 1;
        text = text.Replace("\r\n", "\n");
        string[] lines = text.Split('\n');

        int width = lines.Max(line => line.Length);

        width = Math.Max(width, minimumWidth);

        string borderTop = "╭"  + titleSegment + Repeat('─', width - titleLength) + "╮";
        string output = borderTop + "\n";
        foreach (string line in lines)
        {
            output += "│" + line.PadRight(width) + "│" + "\n";
        }
        
        string borderBot = "╰" + Repeat('─', width) + "╯";
        return output + borderBot;
    }

    public static string Draw(string text)
    {
        return DrawBox(text, null);
    }
    
    public static string Draw(string text, string title)
    {
        return DrawBox(text, title);
    }
}
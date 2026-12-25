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
        text = text.Replace("\r\n", "\n");
        string[] lines = text.Split('\n');

        int length = 0;
        foreach (string line in lines)
        {
            if (line.Length > length)
            {
                length = line.Length;
            }
        }

        if (titleSegment.Length > 0 && titleSegment.Length + 1 > length)
        {
            length = titleLength + 1;
        }

        string borderTop = "╭"  + titleSegment + Repeat('─', length - titleLength) + "╮";
        string content = borderTop + "\n";
        foreach (string line in lines)
        {
            content += "│" + line.PadRight(length) + "│" + "\n";
        }
        
        string borderBot = "╰" + Repeat('─', length) + "╯";
        return content + borderBot;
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
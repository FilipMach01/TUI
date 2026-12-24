namespace TUI;

public static class Box
{
    private static string Repeat(char c, int i)
    {
        return new string(c, i);
    }

    private static string DrawBox(string text, string? title)
    {
        string? titleSegment = title == null ? null : "─ " + title + " ";
        int? titleLenght = titleSegment?.Length;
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

        string borderTop = titleSegment == null || titleLenght == null ?"╭"  +Repeat('─', length) + "╮": "╭" + titleSegment +Repeat('─', length - titleLenght.Value) + "╮";
        string content = borderTop + "\n";
        foreach (string word in lines)
        {
            content += "│" + word.PadRight(length) + "│" + "\n";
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
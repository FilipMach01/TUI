namespace TUI;

public static class Box
{
    private static string Repeat(char c, int i)
    {
        return new string(c, i);
    }

    public static string Draw(string text)
    {
        text = text.Replace("\r\n", "\n");
        string[] lines = text.Split('\n');
        foreach (string line in lines)
        {
            
        }
        int length = 0;
        foreach (string line in lines)
        {
            if (line.Length > length)
            {
                length = line.Length;
            }
        }
        string borderTop = "╭" + Repeat('─', length) + "╮";
        string content = borderTop + "\n";
        foreach (string word in lines)
        {
            content += "│" + word.PadRight(length) + "│" + "\n";
        }
        
        string borderBot = "╰" + Repeat('─', length) + "╯";
        return content + borderBot;
    }
}
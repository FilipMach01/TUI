namespace TUI;

public class Layout
{
    public static string SideBySide(string[] input)
    {
        List<string[]> blocks = new List<string[]>();
        foreach (string multiline in input)
        {
            blocks.Add(multiline.Split("\n"));
        }

        int maxwidth = 0;
        foreach (string[] lines in blocks)
        {
            if (lines.Length > maxwidth)
            {
                maxwidth = lines.Length;
            }
        }

        string output = "";
        for (int i = 0; i < maxwidth; i++)
        {
            output += "\n";
            for (int y = 0; y < blocks.Count; y++)
            {
                output += blocks[y][i];
            }
        }

        return output;
    }
}
namespace TUI;

public class Layout
{
    public static string SideBySide(string[] input)
    {
        List<string[]> blocks = new List<string[]>();
        List<int> lengths = new List<int>();


        foreach (string multiline in input)
        {
            blocks.Add(multiline.Split("\n"));
        }


        foreach (string[] lines in blocks)
        {
            int maxLenght = 0;
            foreach (string line in lines)
            {
                if (line.Length > maxLenght)
                {
                    maxLenght = line.Length;
                }
            }
            lengths.Add(maxLenght);

        }

        int maxHeight = 0;
        foreach (string[] lines in blocks)
        {
            if (lines.Length > maxHeight)
            {
                maxHeight = lines.Length;
            }
        }

        string output = "";
        for (int row = 0; row < maxHeight; row++)
        {
            for (int block = 0; block < blocks.Count; block++)
            {
                string current = row < blocks[block].Length ? blocks[block][row] : "";
                string currentPadRight = current.PadRight(lengths[block]);
                output += currentPadRight;
                if (block < blocks.Count - 1)
                {
                    output += " ";
                }
            }

            if (row < maxHeight - 1)
            {
                output += "\n";
            }
        }

        return output;
    }
}
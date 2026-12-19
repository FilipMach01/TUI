using System.Text;

string Box(string input)
{
    string[] lines = input.Split(Environment.NewLine);
    return ArrayToBox(lines);
};

string Repeat(char c, int i)
{
    return new string(c, i);
}

string ArrayToBox(string[] input)
{
    int length = 0;
    foreach (string line in input)
    {
        if (line.Length > length)
        {
            length = line.Length;
        }
    }
    string n = Environment.NewLine;
    string topBorder = "╭" + Repeat('─', length) + "╮";
    string output = topBorder + n;
    foreach (string line in input)
    {
        output += "│" + line.PadRight(length) + "│" + n;

    }
    string bottomBorder = "╰" + Repeat('─', length) + "╯";
    return output + bottomBorder;
    
}

string SideBySide(string[] input)
{
    List<string[]> blocks = new List<string[]>();
    foreach (string multiline in input)
    {
        blocks.Add(multiline.Split(Environment.NewLine));
    }
    //prvni -> vyske nejvyssiho bloku (kolikrat vnejsi cyklus)
    //druha -> sirka kazdeho bloku 
    // doplnit mezerama kdyz ten blok uz skoncil
}

Console.OutputEncoding = Encoding.Unicode;
string multiLine = @"oeighaao
osighsoghsig
segoishgs
gseoighsg
owaehiugeoihgiohseiohgs";

string[] menu = { "Main Menu", "1. Play", "2. Settings", "3. Quit" };
Console.WriteLine(ArrayToBox(menu));

string box1 = Box(multiLine);
string box2 = ArrayToBox(menu);


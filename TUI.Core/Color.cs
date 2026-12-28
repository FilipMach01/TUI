namespace TUI;

public static class Color
{
    private static string Apply(string input, int colorCode) => $"\u001b[{colorCode}m{input}\u001b[0m";
    public static string Red(string input) => Apply(input, 31);
    public static string Green(string input) => Apply(input, 32);
    public static string Blue(string input) => Apply(input, 34);
    public static string Black(string input) => Apply(input, 30);
    public static string Yellow(string input) => Apply(input, 33);
    public static string Magenta(string input) => Apply(input, 35);
    public static string Cyan(string input) => Apply(input, 36);
    public static string White(string input) => Apply(input, 37);
}
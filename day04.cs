using System.Text;

var example = """
rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???
""";

var exampleTwo = """
rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r
""";

Check("Part 1 example", Part1(Lines(example)), 16);
Check("Part 2 example", Part2(Lines(exampleTwo)), 16);

var lines = File.ReadAllLines("inputs/04.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

bool isValid(string code, string pattern, out string newPattern)
{
    var newPatternBuilder = new StringBuilder(pattern);
    for (int i = 0; i < code.Length; i++)
    {
        if (code[i] == pattern[i])
        {
            continue;
        }
        if (pattern[i] == '?')
        {
            newPatternBuilder[i] = code[i];
            continue;
        }
        if (code[i] == '?')
        {
            continue;
        }
        newPattern = "";
        return false;
    }
    newPattern = newPatternBuilder.ToString();
    return true;
}

int BarcodeLength(string line)
{
outer: for (int n = 1; n < line.Length; n++)
    {
        var pattern = new string('?', n);
        for (int i = 0; i < line.Length; i += n)
        {
            if (!isValid(line[i..Math.Min(i + n, line.Length)], pattern, out pattern))
            {
                continue outer;
            }
        }
        return n;
    }
    return line.Length;
}

long Part1(string[] lines)
{
    return lines.Select(BarcodeLength).Sum();
}

long Part2(string[] lines)
{
    return BarcodeLength(string.Join("", lines));
}


static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

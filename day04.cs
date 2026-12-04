using System.Text;
using System.Diagnostics;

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

var sw = Stopwatch.StartNew();
var p1 = Part1(lines);
Console.WriteLine($"Part 1: {p1}  ({sw.Elapsed.TotalMilliseconds:F2} ms)");

sw.Restart();
var p2 = Part2(lines);
Console.WriteLine($"Part 2: {p2}  ({sw.Elapsed.TotalMilliseconds:F2} ms)");

int BarcodeLength(string line)
{
outer: for (int n = 1; n < line.Length; n++)
    {
        char[] pattern = new char[n];
        Array.Fill(pattern, '?');
        for (int i = 0; i < line.Length; i += 1)
        {
            if (line[i] == pattern[i % n])
            {
                continue;
            }
            if (pattern[i % n] == '?')
            {
                pattern[i % n] = line[i];
                continue;
            }
            if (line[i] == '?')
            {
                continue;
            }
            continue outer;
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

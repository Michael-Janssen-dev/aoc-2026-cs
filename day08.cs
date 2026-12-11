using System.Text;

var example = """
Seed: abcde
Password start: 60
Password length: 8
""";

Check("Part 1 example", Part1(Lines(example)), "dceacbed");
Check("Part 2 example", Part2(Lines(example)), "edebcaac");

var lines = File.ReadAllLines("inputs/08.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

string Part1(string[] lines)
{
    var (seed, start, length) = Parse(lines);
    return Solve(seed, start, length);
}

string Part2(string[] lines)
{
    var (seed, start, length) = Parse(lines);
    return Solve(seed, start + 100000000000000 , length);
}

string Solve(string seed, long start, long length)
{
    var current = new StringBuilder();
    for (long i = 0; i < length; i++)
    {
        current.Append(Find(seed, start + i));
    }
    return current.ToString();
}

(string, long, long) Parse(string[] lines) {
    var seed = lines[0].Split(" ")[1];
    var start = long.Parse(lines[1].Split(" ")[2]) - 1;
    var length = long.Parse(lines[2].Split(" ")[2]);
    return (seed, start, length);
}

char Find(string seed, long i) {
    if (i < seed.Length)
    {
        return seed[(int)i];
    }
    long m = i - seed.Length;
    long n = (long)(Math.Sqrt(8*m - 1) / 2);
    while ((n - 1) * n / 2 > m) n--;
    while (n * (n + 1) / 2 <= m) n++;

    long k = i - (seed.Length + (n - 1) * n / 2);

    return Find(seed, 2 * n - 2 - k);
}

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, string actual, string expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

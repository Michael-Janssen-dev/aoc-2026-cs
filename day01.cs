var example = """
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
""";

Check("Part 1 example", Part1(Lines(example)), 186276);
Check("Part 2 example", Part2(Lines(example)), 193050);

var lines = File.ReadAllLines("inputs/01.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

long Part1(string[] lines) => lines.Select(int.Parse).CountBy(x => x).OrderByDescending(kv => kv.Value).Take(3).Aggregate(1L, (acc, kv) => acc * kv.Key);

long Part2(string[] lines) => lines.Select(int.Parse).CountBy(x => x).OrderBy(kv => kv.Value).Take(3).Aggregate(1L, (acc, kv) => acc * kv.Key);

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

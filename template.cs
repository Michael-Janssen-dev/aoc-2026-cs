var example = """

""";

Check("Part 1 example", Part1(Lines(example)), 0);
// Check("Part 2 example", Part2(Lines(example)), 0);

var lines = File.ReadAllLines("inputs/01.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

long Part1(string[] lines) => 0;
long Part2(string[] lines) => 0;

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

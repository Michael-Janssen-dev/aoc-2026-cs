const string wheel = "roygbv";
const string reverseWheel = "rvbgyo";

List<(string, long)> examplesOne = [("roygbv", 11), ("vbgyor", 30), ("vvvvvv", 35)];
List<(string, long)> examplesTwo = [("vrvbvg", 33), ("groovyyoyo", 55), ("roygbvroygbvroygbv", 103)];

foreach (var (example, one) in examplesOne)
{
    Check("Part 1 example", Part1(example), one);
}

foreach (var (example, two) in examplesTwo)
{
    Check("Part 2 example", Part2(example), two);
}

var input = File.ReadAllText("inputs/02.txt").Trim();

Console.WriteLine($"Part 1: {Part1(input)}");
Console.WriteLine($"Part 2: {Part2(input)}");

long Part1(string input) => Score(input);

long Part2(string input) => (long)wheel.Length * input.Length - input.Max(reverseWheel.IndexOf);

long Score(string input)
{
    long distance = 0;
    char current = 'r';
    foreach (char c in input)
    {
        distance += (wheel.IndexOf(c) - wheel.IndexOf(current) + wheel.Length - 1) % wheel.Length + 1;
        current = c;
    }
    return distance;
}

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

using System.Text.RegularExpressions;

var example = """
[9] [*9] [/2] [1->9] [oct] [bksp]
""";

Check("Part 1 example", Part1(Lines(example)), 4268);
Check("Part 2 example", Part2(Lines(example)), 35332647);

var lines = File.ReadAllLines("inputs/05.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");


static Func<int, int> With(string arg, Func<int, int, int> f)
{
    var n = int.Parse(arg);
    return cur => f(cur, n);
}

static Func<int, int> ParseButton(string token) => token switch
{
    "oct" => cur => int.Parse(Convert.ToString(cur, 8)),
    "bksp" => cur => cur / 10,

    ['*', .. var n] => With(n, (cur, k) => cur * k),
    ['/', .. var n] => With(n, (cur, k) => cur / k),
    _ when token.Split("->") is [var from, var to]
                => cur => int.Parse(cur.ToString().Replace(from, to)),
    _ => With(token, (cur, k) => cur * 10 + k),
};

static IEnumerable<Func<int, int>> ParseAll(string line) => ButtonRegex.Matches(line).Select(m => ParseButton(m.Groups[1].Value.Trim()));


long Part1(string[] lines)
{
    var line = string.Join("", lines).Trim();
    var buttons = ParseAll(line);
    var results = new HashSet<int>();
    var current = new HashSet<int> { 0 };
    for (int presses = 1; presses <= 3; presses++)
    {
        var next = new HashSet<int>();

        foreach (var value in current)
            foreach (var apply in buttons)
                next.Add(apply(value));

        results.UnionWith(next);
        current = next;
    }
    return results.Sum();
}

long Part2(string[] lines) {
    var line = string.Join("", lines).Trim();
    var buttons = ParseAll(line);

    var results = new HashSet<int> { 0 };
    var queue = new Queue<int>();
    queue.Enqueue(0);

    while (queue.TryDequeue(out var value)) {
        foreach (var apply in buttons) {
            var next = apply(value);
            if (next > 9999)
            {
                continue;
            }
            if (results.Add(next)) {
                queue.Enqueue(next);
            }
        }
    }
    return results.Sum();
}

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

partial class Program
{
    [GeneratedRegex(@"\[(.*?)\]")]
    private static partial Regex ButtonRegex { get; }
}

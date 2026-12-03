var examples = """
#.#.#
.....
#.#.#
.....
#.#.#

#...#
.....
.....
.....
#...#

.#..#
.....
.....
.#..#
.....

.....
.....
.##..
.##..
.....

#.###
.##.#
##.##
.#.#.
.##.#

#..#
.##.
.##.
#..#

#...#
.....
..#.#
.....
#.#.#

#...#..
.......
..#...#
.......
#...#..
.......
..#...#

.##..
.##.#
.....
#.##.
..##.
""";

var examplesTwo = """
#...#
.....
.....
.....
#...#

.#...
....#
.....
#....
...#.

..#..
.....
#...#
.....
..#..

....#..
.......
#......
.......
......#
.......
..#....

#..#..#
.......
.......
#..#..#
.......
.......
#..#..#

..#....
....#..
.#....#
...#...
#....#.
..#....
....#..

#.###
.##.#
##.##
.#.#.
.##.#

#######
#######
#######
#######
#######
#######
#######
""";

foreach (var (example, answer) in examples.ReplaceLineEndings("\n").Split("\n\n").Zip([5, 1, 1, 1, 1, 2, 2, 2, 2]))
{
    Check("Part 1 example", Part1(Lines(example)), answer);
}

foreach (var (example, answer) in examplesTwo.ReplaceLineEndings("\n").Split("\n\n").Zip([1,1,1,1,6,6,5,196]))
{
    Check("Part 2 example", Part2(Lines(example)), answer);
}

var lines = File.ReadAllLines("inputs/03.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

long Part1(string[] lines) {
    int count = 0;
    for (int n = 1; n < Math.Min(lines.Length, lines[0].Length); n++)
    {
        for (int y = 0; y + n < lines.Length; y++)
        {
            for (int x = 0; x + n < lines[y].Length; x++)
            {
                if (lines[y][x] == '.')
                {
                    continue;
                }
                if (lines[y + n][x] == '.')
                {
                    continue;
                }
                if (lines[y][x + n] == '.')
                {
                    continue;
                }
                if (lines[y + n][x + n] == '.')
                {
                    continue;
                }
                count += 1;
            }
        }
    }
    return count;
};
// Unga bunga programming
long Part2(string[] lines) {
    int count = 0;
    for (int dy = 0; dy < lines.Length; dy++)
    {
        for (int dx = 1; dx < lines[0].Length; dx++)
        {
            if (dy == 0 && dx == 0) {
                continue;
            }
            for (int y = 0; (y + dy + dx) < lines.Length; y++)
            {
                for (int x = 0; (x + dx) < lines[0].Length; x++)
                {
                    try {
                        if (lines[y][x] == '.')
                        {
                            continue;
                        }
                        if (lines[y + dy][x + dx] == '.')
                        {
                            continue;
                        }
                        if (lines[y + dy + dx][x + dx - dy] == '.')
                        {
                            continue;
                        }
                        if (lines[y + dx][x - dy] == '.')
                        {
                            continue;
                        }
                        count += 1;
                    } catch {
                        continue;
                    }
                }
            }
        }
    }
    return count;
};

static string[] Lines(string input) => input.ReplaceLineEndings("\n").Split("\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, long actual, long expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

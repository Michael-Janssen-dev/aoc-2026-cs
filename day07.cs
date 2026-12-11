#:package Microsoft.Z3@*
using System.Text.RegularExpressions;
using Microsoft.Z3;

var example = """
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
""";

(Regex, Func<Match, Pos>)[] rules =
[
    (new(@"(\w+) is at (-?\d+),(-?\d+)"),                m => new At(I(m, 2), I(m, 3))),
    (new(@"(\w+) is ([-+]?\d+),([-+]?\d+) from (\w+)"), m => new From(I(m, 2), I(m, 3), m.Groups[4].Value)),
    (new(@"(\w+) is between (\w+) and (\w+)"),           m => new Between(m.Groups[2].Value, m.Groups[3].Value)),
];

static int I(Match m, int g) => int.Parse(m.Groups[g].Value);

Check("Part 1 example", Part1(Lines(example)), (10185, 13797));

var lines = File.ReadAllLines("inputs/07.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");

(long, long) Solve(string[] lines, string target)
{
    using var ctx = new Context();
    var solver = ctx.MkSolver();
    var vars = new Dictionary<string, (RealExpr X, RealExpr Y)>();
    var two = ctx.MkReal(2);
    (RealExpr X, RealExpr Y) V(string id) =>
            vars.TryGetValue(id, out var v) ? v : vars[id] = (ctx.MkRealConst($"{id}_x"), ctx.MkRealConst($"{id}_y"));

    foreach (var (name, rule) in ParseRules(lines))
    {
        var n = V(name);
        switch (rule)
        {
            case At(var x, var y):
                solver.Add(ctx.MkEq(n.X, ctx.MkReal(x)), ctx.MkEq(n.Y, ctx.MkReal(y)));
                break;
            case From(var dx, var dy, var anchor):
                var p = V(anchor);
                solver.Add(ctx.MkEq(n.X, ctx.MkAdd(p.X, ctx.MkReal(dx))),
                            ctx.MkEq(n.Y, ctx.MkAdd(p.Y, ctx.MkReal(dy))));
                break;
            case Between(var a, var b):
                var (pa, pb) = (V(a), V(b));
                solver.Add(ctx.MkEq(ctx.MkMul(two, n.X), ctx.MkAdd(pa.X, pb.X)),
                            ctx.MkEq(ctx.MkMul(two, n.Y), ctx.MkAdd(pa.Y, pb.Y)));
                break;
        }
    }

    if (solver.Check() != Status.SATISFIABLE) throw new Exception("No solution");

    var t = V(target);
    var rx = (RatNum)solver.Model.Eval(t.X, true);
    var ry = (RatNum)solver.Model.Eval(t.Y, true);

    return (rx.Numerator.Int64, ry.Numerator.Int64);
}

(long, long) Part1(string[] lines)
{
    return Solve(lines, "SHOVEL");
}
;
(long, long) Part2(string[] lines)
{
    return Solve(lines, "X");
}
;

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, (long, long) actual, (long, long) expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

List<(string, Pos)> ParseRules(string[] lines)
{
    var positions = new List<(string, Pos)>();
    foreach (var line in lines)
        foreach (var (regex, map) in rules)
            if (regex.Match(line) is { Success: true } m)
            {
                positions.Add((m.Groups[1].Value, map(m)));
                break;
            }
    return positions;
}

record class Between(string A, string B);
record class From(long Dx, long Dy, string Anchor);
record class At(long X, long Y);
union Pos(Between, From, At);

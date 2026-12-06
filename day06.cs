var example = """
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
""";

Check("Part 1 example", Part1(Lines(example)).ToString(), "6");

var exampleTargets = new Dictionary<int, (int x, int y)>
{
    [1] = (11, 20),
    [2] = (10, 22),
    [3] = (12, 20),
};
Check("Part 2 example", Part2(Lines(example), exampleTargets, 7).ToString(), (12, 22).ToString());

var lines = File.ReadAllLines("inputs/06.txt");

Console.WriteLine($"Part 1: {Part1(lines)}");
var inputTargets = new Dictionary<int, (int x, int y)>
{
    [1] = (47, 30),
    [2] = (29, 59),
    [3] = (56, 35),
};
Console.WriteLine($"Part 2: {Part2(lines, inputTargets, 2026)}");

long Part1(string[] lines)
{
    var nodes = Parse(lines);
    int n = nodes.Count;
    int k = (int)Math.Sqrt(n);
    var pos = Positions(nodes, k);

    return pos.First(kv => kv.Value == (k / 2, k / 2)).Key;
}

(long, long) Part2(string[] lines, Dictionary<int, (int x, int y)> target, int node)
{
    var nodes = Parse(lines);
    int n = nodes.Count;
    int k = (int)Math.Sqrt(n);
    var pos = Positions(nodes, k);

    var anchor = target.Keys.First();
    var origin = pos[anchor];

    Func<int, int, (int x, int y)>[] transforms =
    [
        (x, y) => ( x,  y),
        (x, y) => (-y,  x),
        (x, y) => (-x, -y),
        (x, y) => ( y, -x),
        (x, y) => ( x, -y),
        (x, y) => (-x,  y),
        (x, y) => (-y, -x),
        (x, y) => ( y,  x)
    ];

    foreach (var t in transforms)
    {
        bool fits = target.Keys.All(id =>
        {
            var d = t(pos[id].x - origin.x, pos[id].y - origin.y);
            return (target[anchor].x + d.x, target[anchor].y + d.y) == target[id];
        });
        if (!fits) continue;

        var r = t(pos[node].x - origin.x, pos[node].y - origin.y);
        return (target[anchor].x + r.x, target[anchor].y + r.y);
    }
    return (-1, -1);

}

Dictionary<int, HashSet<int>> Parse(string[] lines)
{
    Dictionary<int, HashSet<int>> nodes = [];
    foreach (var line in lines)
    {
        int i = line.IndexOf('-');
        var left = int.Parse(line[..i]);
        var right = line[(i + 1)..].Split(",").Select(int.Parse).ToHashSet();
        if (!nodes.TryGetValue(left, out var node))
        {
            node = [];
            nodes[left] = node;
        }
        foreach (var r in right)
        {
            node.Add(r);
            if (!nodes.TryGetValue(r, out var rNode))
            {
                rNode = [];
                nodes[r] = rNode;
            }
            rNode.Add(left);
        }
    }
    return nodes;
}

Dictionary<int, (int x, int y)> Positions(Dictionary<int, HashSet<int>> graph, int k)
{
    int a = graph.First(kv => kv.Value.Count == 2).Key;
    var dA = Distances(graph, a);
    int b = graph.First(kv => kv.Value.Count == 2 && dA[kv.Key] == k - 1).Key;
    var dB = Distances(graph, b);

    var pos = new Dictionary<int, (int x, int y)>();
    foreach (var id in graph.Keys)
    {
        int x = (dA[id] - dB[id] + k - 1) / 2;
        pos[id] = (x, dA[id] - x);
    }
    return pos;
}

Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> graph, int start)
{
    var dist = new Dictionary<int, int> { [start] = 0 };
    var queue = new Queue<int>();
    queue.Enqueue(start);
    while (queue.Count > 0)
    {
        int cur = queue.Dequeue();
        foreach (int next in graph[cur])
            if (dist.TryAdd(next, dist[cur] + 1))
                queue.Enqueue(next);

    }
    return dist;
}

static string[] Lines(string input) => input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

static void Check(string name, string actual, string expected)
{
    Console.ForegroundColor = actual == expected ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{name}: {actual} (expected {expected})");
    Console.ResetColor();
}

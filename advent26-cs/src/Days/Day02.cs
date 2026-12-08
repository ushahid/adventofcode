namespace AdventOfCode.Days.Day02;

[Day(2)]
public sealed class Day02 : ISolver
{
    public string PartOne(string input)
    {
        var dist = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5},
        };

        input = "r" + input;

        long total = 0;
        foreach (var (first, second) in input.Zip(input.Skip(1)))
        {
            long d = dist[second] - dist[first];
            if (d <= 0) {
                d += 6;
            }
            total += d;
        }
        return total.ToString();
    }

    public string PartTwo(string input)
    {
        var dist = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5},
        };
        var distance = 0;
        var order = "rvbgyo";
        var prev = 'r';
        for (var i = 0; i < order.Length; i++)
        {
            var count = input.Count(order[i]);
            if (count > 0)
            {
                distance +=  (count - 1) * 6;
                int d = dist[order[i]] - dist[prev];
                if (d <= 0) {
                    d += 6;
                }
                distance += d;
                prev = order[i];
            }
        }
        return distance.ToString();
    }
}

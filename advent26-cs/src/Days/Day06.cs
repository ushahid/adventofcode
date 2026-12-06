using System.Runtime.InteropServices;
namespace AdventOfCode.Days;

[Day(6)]
public sealed class Day06 : ISolver
{
    public static Dictionary<int, HashSet<int>> ParseInput(string input)
    {
        var graph = new Dictionary<int, HashSet<int>>();
        foreach (var line in input.Split('\n'))
        {
            var vals = line.Split('-');
            int node = int.Parse(vals[0]);
            foreach(var nbr in vals[1].Split(','))
            {
                var nbrInt = int.Parse(nbr);
                (CollectionsMarshal.GetValueRefOrAddDefault(graph, node, out _) ??= new()).Add(nbrInt);
                (CollectionsMarshal.GetValueRefOrAddDefault(graph, nbrInt, out _) ??= new()).Add(node);
            }
        }
        return graph;
    }

    public string PartOne(string input)
    {
        var graph = ParseInput(input);
        var corners = graph.Where(p => p.Value.Count <= 3).Select(p => p.Key).ToArray();
        var seen = new HashSet<int>();
        var queue = new Queue<int>(corners);
        int last = -1;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (seen.Add(current))
            {
                last = current;
                foreach (var nbr in graph[current])
                    queue.Enqueue(nbr);
                
            }   
        }
        return last.ToString();
    }

    public string PartTwo(string input)
    {
        return "Not Implemented";
    }
}

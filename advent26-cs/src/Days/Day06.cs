using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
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
        var edges = graph.Where(p => p.Value.Count <= 3).Select(p => p.Key).ToArray();
        var seen = new HashSet<int>();
        var queue = new Queue<int>(edges);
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

    private static int[,] constructGrid(Dictionary<int, HashSet<int>> graph)
    {
        var dim = (int) Math.Sqrt(graph.Count);
        var grid = new int[dim, dim];
        var corners = graph.Where(p => p.Value.Count <= 2).Select(p => p.Key).ToArray();

        var nbrs = graph[corners[0]].ToArray();
        grid[0, 0] = corners[0];
        grid[0, 1] = nbrs[0];
        grid[1, 0] = nbrs[1];
        // fill in the top row and left col
        for (int c = 2; c < dim; c++)
        {
            var nbr = graph[grid[0, c-1]].Where(x => (graph[x].Count <= 3) && x != grid[0, c-2]).ToArray();
            grid[0, c] = nbr[0];
        }
        for (int r = 2; r < dim; r++)
        {
            var nbr = graph[grid[r - 1, 0]].Where(x => (graph[x].Count <= 3) && x != grid[r - 2, 0]).ToArray();
            grid[r, 0] = nbr[0];
        }
        for (int r = 1; r < dim; r++)
        {
            for (int c = 1; c < dim; c++)
            {
                var top = graph[grid[r - 1, c]];
                var left = graph[grid[r, c - 1]];
                var common = top.Intersect(left).Where(x => x != grid[r - 1, c - 1]).ToArray();
                grid[r, c] = common[0];
            }
        }
        return grid;
    }

    private static (int row, int col) findCoord(int[,] grid, int node)
    {
        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                if (grid[r, c] == node)
                    return (r, c);
            }
            
        }
        return (-1, -1);
    }

    private static (int u, int v) Orient(int r, int c, bool swapAxes, bool flipR, bool flipC)
    {
        int rr = flipR ? -r : r;
        int cc = flipC ? -c : c;
        return swapAxes ? (cc, rr) : (rr, cc);
    }


    public string PartTwo(string input)
    {
        var graph = ParseInput(input);
        var grid = constructGrid(graph);
        (int r1, int c1) = findCoord(grid, 1);
        (int r2, int c2) = findCoord(grid, 2);
        (int r3, int c3) = findCoord(grid, 3);
        var (rTarget, cTarget) = findCoord(grid, 2026);
        
        // Target coordinates (x, y) given by the problem statement
        long x1 = 47, y1 = 30;
        long x2 = 29, y2 = 59;
        long x3 = 56, y3 = 35;

        bool[] bools = [false, true];
        foreach (bool swapAxes in bools)
        foreach (bool flipR in bools)
        foreach (bool flipC in bools)
        {
            var (u1, v1) = Orient(r1, c1, swapAxes, flipR, flipC);
            var (u2, v2) = Orient(r2, c2, swapAxes, flipR, flipC);
            var (u3, v3) = Orient(r3, c3, swapAxes, flipR, flipC);

            bool match2 = (u2 - u1) == x2 - x1 && (v2 - v1) == y2 - y1;
            bool match3 = (u3 - u1) == x3 - x1 && (v3 - v1) == y3 - y1;

            if (match2 && match3)
            {
                var (uT, vT) = Orient(rTarget, cTarget, swapAxes, flipR, flipC);
                long finalX = x1 + (uT - u1);
                long finalY = y1 + (vT - v1);
                return $"{finalX},{finalY}";
            }
        }
        return "No valid transformation";
    }
}

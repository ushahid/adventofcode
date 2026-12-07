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

        // Solve affine transformation:
        // x = a*r + b*c + tx
        // y = d*r + e*c + ty
        long det = (r1 - r3) * (c2 - c3) - (r2 - r3) * (c1 - c3);

        long a = ((x1 - x3) * (c2 - c3) - (x2 - x3) * (c1 - c3)) / det;
        long b = ((r1 - r3) * (x2 - x3) - (r2 - r3) * (x1 - x3)) / det;
        long tx = x1 - a * r1 - b * c1;

        long d = ((y1 - y3) * (c2 - c3) - (y2 - y3) * (c1 - c3)) / det;
        long e = ((r1 - r3) * (y2 - y3) - (r2 - r3) * (y1 - y3)) / det;
        long ty = y1 - d * r1 - e * c1;

        // Apply transformation to light 2026
        long finalX = a * rTarget + b * cTarget + tx;
        long finalY = d * rTarget + e * cTarget + ty;

        return $"{finalX},{finalY}";
    }
}

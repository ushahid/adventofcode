namespace AdventOfCode.Days.Day10;


public record Position(int Row, int Col);

public record Map(Position[] Robots, Position[] Shelters, int NumRows, int NumCols, char[,] Grid);


public class ArrayEqualityComparer<T> : IEqualityComparer<T[]>
{
    public bool Equals(T[]? x, T[]? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;
        return x.AsSpan().SequenceEqual(y);
    }

    public int GetHashCode(T[] obj)
    {
        var hash = new HashCode();
        foreach (var item in obj)
        {
            hash.Add(item);
        }
        return hash.ToHashCode();
    }
}


[Day(10)]
public sealed class Day10 : ISolver
{
    public static Map[] ParseInput(string input)
    {
        Map[] maps = [];
        var grids = input.Split("\n\n");
        foreach(var g in grids)
        {
            Position[] robots = [];
            Position[] shelters = [];
            var lines = g.Split('\n');
            int numRows = lines.Length;
            int numCols = lines[0].Length;
            char[,] grid = new char[numRows, numCols];
            foreach(var (row, line) in lines.Index())
            {
                for (int col = 0; col < line.Length; col++)
                {
                    grid[row, col] = line[col];
                    if(line[col] == '@')
                    {
                        robots = [.. robots, new Position(row, col)];
                        grid[row, col] = '.';
                    }
                    if(line[col] == 'S')
                    {
                        shelters = [.. shelters, new Position(row, col)];
                        grid[row, col] = '.';
                    }
                }
            }
            maps = [..maps, new Map(robots, shelters, numRows, numCols, grid)];
        }
        return maps;
    }

    public static void PrintMap(Map m)
    {
        Console.WriteLine($"Number of rows: {m.NumRows}");
        Console.WriteLine($"Number of cols: {m.NumCols}");
        foreach(var (idx, r) in m.Robots.Index())
            Console.WriteLine($"Robot #{idx}: ({r.Row}, {r.Col})");
        for(int row = 0; row < m.NumRows; row++)
        {
            for(int col = 0; col < m.NumCols; col++)
            {
                Console.Write(m.Grid[row, col]);
            }
            Console.Write('\n');
        }
    }

    public string PartOne(string input)
    {
        Position[] deltas = [new(-1, 0), new(1, 0), new(0, -1), new(0, 1)];
        var maps = ParseInput(input);
        long totalCost = 1;
        foreach(var map in maps)
        {
            int mapCost = 0;
            foreach(var (rIdx, robot) in map.Robots.Index())
            {
                int cost = -1;
                var seen = new HashSet<Position>();
                var horizon = new Queue<(Position, int)>();
                horizon.Enqueue((robot, 0));
                seen.Add(robot);
                while(horizon.Count > 0)
                {
                    var (current, score) = horizon.Dequeue();
                    foreach(var d in deltas)
                    {
                        var next = new Position(current.Row + d.Row, current.Col + d.Col);
                        if (next.Row >= 0 && next.Row < map.NumRows && next.Col >= 0 && next.Col < map.NumCols && !seen.Contains(next))
                        {
                            if (next == map.Shelters[rIdx])
                            {
                                cost = score + 1;
                                break;
                            } else if (map.Grid[next.Row, next.Col] == '.')
                            {
                                horizon.Enqueue((next, score + 1));
                                seen.Add(next);
                            }
                        }
                    }
                    if (cost != -1)
                        break;
                }
                if (cost != -1)
                {
                    mapCost += cost;
                } else {
                    Console.WriteLine($"No path exists for {robot.Row}, {robot.Col}!");
                }
            }
            totalCost *= mapCost;
        }
        return totalCost.ToString();
    }

    public string PartTwo(string input)
    {
        Position[] deltas = [new(-1, 0), new(1, 0), new(0, -1), new(0, 1)];
        var maps = ParseInput(input);
        long totalCost = 1;

        foreach (var map in maps)
        {
            var distToShelter = BuildShelterDistanceMaps(map, deltas);
            int cost = -1;
            var bestG = new Dictionary<Position[], int>(new ArrayEqualityComparer<Position>());
            var frontier = new PriorityQueue<Position[], int>();

            int startH = Heuristic(map.Robots, distToShelter);
            bestG[map.Robots] = 0;
            frontier.Enqueue(map.Robots, startH);

            while (frontier.Count > 0)
            {
                var current = frontier.Dequeue();
                int g = bestG[current];

                if (IsGoal(current, map.Shelters))
                {
                    cost = g;
                    break;
                }

                foreach (var d in deltas)
                {
                    Position[] allNext = new Position[current.Length];
                    for (int i = 0; i < current.Length; i++)
                    {
                        var robot = current[i];
                        var next = new Position(robot.Row + d.Row, robot.Col + d.Col);
                        bool valid = next.Row >= 0 && next.Row < map.NumRows
                                && next.Col >= 0 && next.Col < map.NumCols
                                && map.Grid[next.Row, next.Col] != '#';
                        allNext[i] = valid ? next : robot;
                    }

                    int nextG = g + 1;
                    if (bestG.TryGetValue(allNext, out int prevG) && prevG <= nextG)
                        continue;

                    bestG[allNext] = nextG;
                    int f = nextG + Heuristic(allNext, distToShelter);
                    frontier.Enqueue(allNext, f);
                }
            }

            if (cost != -1)
            {
                totalCost *= cost;
            }
            else
            {
                Console.WriteLine("No path exists!");
            }
        }

        return totalCost.ToString();
    }

    private static int[][,] BuildShelterDistanceMaps(Map map, Position[] deltas)
    {
        var mapsByShelter = new int[map.Shelters.Length][,];
        for (int i = 0; i < map.Shelters.Length; i++)
        {
            var dist = new int[map.NumRows, map.NumCols];
            for (int r = 0; r < map.NumRows; r++)
                for (int c = 0; c < map.NumCols; c++)
                    dist[r, c] = int.MaxValue / 4;

            var shelter = map.Shelters[i];
            var queue = new Queue<Position>();
            dist[shelter.Row, shelter.Col] = 0;
            queue.Enqueue(shelter);

            while (queue.Count > 0)
            {
                var curr = queue.Dequeue();
                int nextDist = dist[curr.Row, curr.Col] + 1;
                foreach (var d in deltas)
                {
                    int nr = curr.Row + d.Row;
                    int nc = curr.Col + d.Col;
                    if (nr >= 0 && nr < map.NumRows && nc >= 0 && nc < map.NumCols
                        && map.Grid[nr, nc] != '#' && dist[nr, nc] > nextDist)
                    {
                        dist[nr, nc] = nextDist;
                        queue.Enqueue(new Position(nr, nc));
                    }
                }
            }

            mapsByShelter[i] = dist;
        }
        return mapsByShelter;
    }

    private static int Heuristic(Position[] robots, int[][,] distToShelter)
    {
        int maxDist = 0;
        for (int i = 0; i < robots.Length; i++)
        {
            int dist = distToShelter[i][robots[i].Row, robots[i].Col];
            if (dist > maxDist)
                maxDist = dist;
        }
        return maxDist;
    }

    private static bool IsGoal(Position[] robots, Position[] shelters)
    {
        for (int i = 0; i < robots.Length; i++)
        {
            if (robots[i] != shelters[i])
                return false;
        }
        return true;
    }
}

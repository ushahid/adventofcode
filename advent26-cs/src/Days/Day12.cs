using System;
using System.Collections.Generic;

namespace AdventOfCode.Days.Day12;

[Day(12)]
public sealed class Day12 : ISolver
{
    private enum Dir
    {
        Left = -1,
        Right = 1,
        Up = -1000,
        Down = 1000
    }

    private static readonly Dir[] AllDirs = { Dir.Left, Dir.Right, Dir.Up, Dir.Down };

    private sealed class RoomData
    {
        public Dictionary<int, char> Recursive { get; } = new();
        public Dictionary<int, char> Mundane { get; } = new();
    }

    public string PartOne(string input)
    {
        var (rooms, gridSize) = ParseRooms(input);
        var doors = BuildDoors(gridSize);

        // Base step table for '.' cells: moving in `dir` then turning to `e` (e != dir) costs 1.
        var steps = new Dictionary<char, Dictionary<Dir, Dictionary<Dir, long>>>
        {
            ['.'] = CreateBaseDotSteps()
        };

        // 1 mundane pass + 9 recursive passes (matching the reference implementation)
        var passes = new List<Func<RoomData, Dictionary<int, char>>> { r => r.Mundane };
        for (int i = 0; i < 9; i++)
        {
            passes.Add(r => r.Recursive);
        }

        foreach (var selectGrid in passes)
        {
            var nextSteps = new Dictionary<char, Dictionary<Dir, Dictionary<Dir, long>>>();
            foreach (var (name, room) in rooms)
            {
                var grid = selectGrid(room);
                var perDir = new Dictionary<Dir, Dictionary<Dir, long>>();
                foreach (var dir in AllDirs)
                {
                    perDir[dir] = Flatten(grid, doors, steps, dir);
                }
                nextSteps[name] = perDir;
            }
            steps = nextSteps;
        }

        long ans = steps['T'][Dir.Left][Dir.Right] - 1;
        return ans.ToString();
    }

    public string PartTwo(string input)
    {
        return "*";
    }

    private static Dictionary<Dir, Dictionary<Dir, long>> CreateBaseDotSteps()
    {
        var map = new Dictionary<Dir, Dictionary<Dir, long>>();
        foreach (var d in AllDirs)
        {
            var inner = new Dictionary<Dir, long>();
            foreach (var e in AllDirs)
            {
                if (e != d)
                {
                    inner[e] = 1;
                }
            }
            map[d] = inner;
        }
        return map;
    }

    private static Dictionary<Dir, int> BuildDoors(int n)
    {
        int half = n / 2;
        return new Dictionary<Dir, int>
        {
            [Dir.Left] = half * ((int)Dir.Right + (int)Dir.Down + (int)Dir.Left),
            [Dir.Right] = half * ((int)Dir.Right + (int)Dir.Down + (int)Dir.Right),
            [Dir.Up] = half * ((int)Dir.Right + (int)Dir.Down + (int)Dir.Up),
            [Dir.Down] = half * ((int)Dir.Right + (int)Dir.Down + (int)Dir.Down)
        };
    }

    private static Dictionary<Dir, long> Flatten(
        Dictionary<int, char> room,
        Dictionary<Dir, int> doors,
        Dictionary<char, Dictionary<Dir, Dictionary<Dir, long>>> steps,
        Dir startDir)
    {
        var dist = new Dictionary<(int pos, Dir dir), long>();
        var pq = new PriorityQueue<(int pos, Dir dir), long>();

        int startPos = doors[startDir];
        dist[(startPos, startDir)] = 0;
        pq.Enqueue((startPos, startDir), 0);

        while (pq.TryDequeue(out var state, out long cost))
        {
            if (dist.TryGetValue(state, out long best) && cost > best)
            {
                continue;
            }

            var (pos, dir) = state;
            if (room.TryGetValue(pos, out char cell) &&
                steps.TryGetValue(cell, out var byDir) &&
                byDir.TryGetValue(dir, out var transitions))
            {
                foreach (var (e, edgeCost) in transitions)
                {
                    int nextPos = pos + (int)e;
                    Dir nextDir = Opposite(e);
                    long nextCost = cost + edgeCost;
                    var nextState = (nextPos, nextDir);

                    if (!dist.TryGetValue(nextState, out long prev) || nextCost < prev)
                    {
                        dist[nextState] = nextCost;
                        pq.Enqueue(nextState, nextCost);
                    }
                }
            }
        }

        var result = new Dictionary<Dir, long>();
        foreach (var (e, doorPos) in doors)
        {
            int exitPos = doorPos + (int)e;
            Dir exitDir = Opposite(e);
            if (dist.TryGetValue((exitPos, exitDir), out long totalCost))
            {
                result[e] = totalCost;
            }
        }

        return result;
    }

    private static Dir Opposite(Dir d) => d switch
    {
        Dir.Left => Dir.Right,
        Dir.Right => Dir.Left,
        Dir.Up => Dir.Down,
        Dir.Down => Dir.Up,
        _ => throw new ArgumentOutOfRangeException(nameof(d))
    };

    private static (Dictionary<char, RoomData> rooms, int gridSize) ParseRooms(string input)
    {
        var rooms = new Dictionary<char, RoomData>();
        int gridSize = 0;

        string[] chunks = input.Split("Room \"", StringSplitOptions.RemoveEmptyEntries);
        foreach (string chunk in chunks)
        {
            string trimmed = chunk.TrimStart();
            if (trimmed.Length < 3 || trimmed[1] != '"')
            {
                continue;
            }

            char name = trimmed[0];
            string[] tokens = trimmed[2..].Split((char[])null!, StringSplitOptions.RemoveEmptyEntries);
            
            var rows = new List<string>();
            for (int i = 1; i < tokens.Length; i++)
            {
                rows.Add(tokens[i]);
            }

            if (rows.Count == 0)
            {
                continue;
            }

            int n = rows[0].Length;
            gridSize = n;

            var data = new RoomData();
            ParseGrid(rows.GetRange(0, n), data.Recursive);
            ParseGrid(rows.GetRange(n, n), data.Mundane);
            rooms[name] = data;
        }

        return (rooms, gridSize);
    }

    private static void ParseGrid(List<string> lines, Dictionary<int, char> target)
    {
        for (int r = 0; r < lines.Count; r++)
        {
            string line = lines[r];
            for (int c = 0; c < line.Length; c++)
            {
                char ch = line[c];
                if (ch != '#')
                {
                    int pos = c + r * (int)Dir.Down;
                    target[pos] = ch;
                }
            }
        }
    }
}
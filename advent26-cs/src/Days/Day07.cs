using System.ComponentModel.DataAnnotations;

namespace AdventOfCode.Days;
using System.Text.RegularExpressions;
using System.Diagnostics;

public abstract record Direction
{
    public record At(int X, int Y) : Direction;
    public record From(int X, int Y, string Source) : Direction;
    public record Between(string A, string B) : Direction;
}


[Day(7)]
public sealed class Day07 : ISolver
{
    public static Dictionary<string, List<Direction>> ParseInput(string input)
    {
        var map = new Dictionary<string, List<Direction>>();
        foreach(var line in input.Split("\n"))
        {
            if (line.Contains("at")){
                string pattern = @"([A-Z]+) is at (\d+),(\d+)";
                Match match = Regex.Match(line, pattern);
                if (match.Success)
                {
                    var key = match.Groups[1].Value;
                    if (!map.ContainsKey(key))
                    {
                        map[key] = [];
                    }
                    map[key] = [.. map[key], new Direction.At(
                        int.Parse(match.Groups[2].Value),
                        int.Parse(match.Groups[3].Value)
                        )];
                } else
                    throw new FormatException($"Could not parse {line}");
            } else if (line.Contains("from"))
            {
                string pattern = @"([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)";
                Match match = Regex.Match(line, pattern);
                if (match.Success)
                {
                    var key = match.Groups[1].Value;
                    if (!map.ContainsKey(key))
                    {
                        map[key] = [];
                    }
                    map[key] = [.. map[key], new Direction.From(
                        int.Parse(match.Groups[2].Value),
                        int.Parse(match.Groups[3].Value),
                        match.Groups[4].Value
                    )];
                } else 
                    throw new FormatException($"Could not parse {line}");
                
            } else if (line.Contains("between"))
            {
                string pattern = @"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)";
                Match match = Regex.Match(line, pattern);
                if (match.Success)
                {
                    var key = match.Groups[1].Value;
                    if (!map.ContainsKey(key))
                    {
                        map[key] = [];
                    }
                    string[] arr = [match.Groups[2].Value, match.Groups[3].Value];
                    arr.Sort();
                    map[key] = [.. map[key], new Direction.Between(
                            arr[0],
                            arr[1]
                        )];
                } else 
                    throw new FormatException($"Could not parse {line}");
            }
        }
        return map;
    }
    static (int, int) AddOffset((int X, int Y) basePos, int dx, int dy) =>
        (basePos.X + dx, basePos.Y + dy);

    static (int, int) Interpolate((int X, int Y) A, (int X, int Y) B) =>
            ((A.X + B.X) / 2, (A.Y + B.Y) / 2);
    static (int, int)? Resolve(string key, Dictionary<string, List<Direction>> map)
    {
        Console.WriteLine($"Looking for {key}");
        if (!map.ContainsKey(key))
        {
            Console.WriteLine($"{key} not found");
            return null;
        }
        foreach (var dir in map[key])
        {
            Console.WriteLine($"{key} {dir}");
            switch (dir)
            {
                case Direction.At(int X, int Y):
                    return(X, Y);
                case Direction.From(int X, int Y, string Source):
                    var res = Resolve(Source, map);
                    if (res is not null)
                        return AddOffset(res.GetValueOrDefault(), X, Y);
                    break;
                case Direction.Between(string A, string B):
                    var ra = Resolve(A, map);
                    var rb = Resolve(B, map);
                    if (ra is not null && rb is not null)
                        return Interpolate(ra.GetValueOrDefault(), rb.GetValueOrDefault());
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Direction));
            }
        }
        return null;
    }

    public string PartOne(string input)
    {
        var map = ParseInput(input);
        var res = Resolve("SHOVEL", map);
        if (res is null)
        {
            throw new UnreachableException("Could not find SHOVEL");
        }
        (var X, var Y) = res.GetValueOrDefault();
        return $"{X},{Y}";
    }

    public string PartTwo(string input)
    {
        var map = ParseInput(input);
        bool someMatch;
        var merged = new HashSet<(string, string)>();
        var keys = map.Keys.ToArray();
        keys.Sort();
        do
        {
            someMatch = false;
            for (var i = 0; i < keys.Length; i++)
            {
                for (var j = i + 1; j < keys.Length; j++)
                {
                    var match = false;
                    foreach (var v1 in map[keys[i]])
                    {
                        foreach (var v2 in map[keys[j]])
                        {
                            if (v1 == v2)
                                match = true;
                        }
                    }
                    if (match && merged.Add((keys[i], keys[j])))
                    {
                        List<Direction> mix = [.. map[keys[i]], .. map[keys[j]]];
                        map[keys[i]] = [.. mix];
                        map[keys[j]] = [.. mix];
                        someMatch = true;
                    }
                }
            }        
        } while (someMatch);
        
        var res = Resolve("X", map);
        if (res is null)
        {
            throw new UnreachableException("Could not find X");
        }
        (var X, var Y) = res.GetValueOrDefault();
        return $"{X},{Y}";
    }
}

namespace AdventOfCode.Days.Day07;

using System.Text.RegularExpressions;
using System.Diagnostics;
using Microsoft.Z3;

public abstract record Operation
{
    public record At(int X, int Y) : Operation;
    public record From(int X, int Y, string Source) : Operation;
    public record Between(string A, string B) : Operation;
}


[Day(7)]
public sealed class Day07 : ISolver
{
    public static Dictionary<string, List<Operation>> ParseInput(string input)
    {
        var map = new Dictionary<string, List<Operation>>();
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
                    map[key] = [.. map[key], new Operation.At(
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
                    map[key] = [.. map[key], new Operation.From(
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
                    map[key] = [.. map[key], new Operation.Between(
                            match.Groups[2].Value,
                            match.Groups[3].Value
                        )];
                } else 
                    throw new FormatException($"Could not parse {line}");
            } else
            {
                throw new FormatException($"Could not parse {line}");
            }
        }
        return map;
    }
    static (int, int) AddOffset((int X, int Y) basePos, int dx, int dy) =>
        (basePos.X + dx, basePos.Y + dy);

    static (int, int) Interpolate((int X, int Y) A, (int X, int Y) B) =>
            ((A.X + B.X) / 2, (A.Y + B.Y) / 2);
    static (int, int)? Resolve(string key, Dictionary<string, List<Operation>> map)
    {
        if (!map.ContainsKey(key))
        {
            return null;
        }
        foreach (var dir in map[key])
        {
            switch (dir)
            {
                case Operation.At(int X, int Y):
                    return(X, Y);
                case Operation.From(int X, int Y, string Source):
                    var res = Resolve(Source, map);
                    if (res is not null)
                        return AddOffset(res.GetValueOrDefault(), X, Y);
                    break;
                case Operation.Between(string A, string B):
                    var ra = Resolve(A, map);
                    var rb = Resolve(B, map);
                    if (ra is not null && rb is not null)
                        return Interpolate(ra.GetValueOrDefault(), rb.GetValueOrDefault());
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Operation));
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

        var locations = new Dictionary<string, RealExpr>();
        using Context ctx = new Context();
        Solver solver = ctx.MkSolver();

        RealExpr GetOrCreate(string name)
        {
            if (!locations.TryGetValue(name, out var expr))
            {
                expr = ctx.MkRealConst(name);
                locations[name] = expr;
            }
            return expr;
        }

        foreach(var (key, vals) in map)
        {
            foreach (var dir in vals)
            {
                switch (dir)
                {
                    case Operation.At(int X, int Y):
                        solver.Add(ctx.MkEq(GetOrCreate($"{key}_X"), ctx.MkInt(X)));
                        solver.Add(ctx.MkEq(GetOrCreate($"{key}_Y"), ctx.MkInt(Y)));
                        break;
                    case Operation.From(int X, int Y, string Source):
                        solver.Add(ctx.MkEq(GetOrCreate($"{key}_X"), ctx.MkAdd(GetOrCreate($"{Source}_X"), ctx.MkInt(X))));
                        solver.Add(ctx.MkEq(GetOrCreate($"{key}_Y"), ctx.MkAdd(GetOrCreate($"{Source}_Y"), ctx.MkInt(Y))));
                        break;
                    case Operation.Between(string A, string B):
                        solver.Add(ctx.MkEq(
                            ctx.MkMul(ctx.MkInt(2), GetOrCreate($"{key}_X")),
                            ctx.MkAdd(GetOrCreate($"{A}_X"), GetOrCreate($"{B}_X"))));
                        solver.Add(ctx.MkEq(
                            ctx.MkMul(ctx.MkInt(2), GetOrCreate($"{key}_Y")),
                            ctx.MkAdd(GetOrCreate($"{A}_Y"), GetOrCreate($"{B}_Y"))));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(Operation));
                }
            }
        }

        if (solver.Check() == Status.SATISFIABLE)
        {
            Model model = solver.Model;
            var x = model.Evaluate(GetOrCreate("X_X"));
            var y = model.Evaluate(GetOrCreate("X_Y"));
            return $"{x},{y}";
        }
        else
        {
            return "No solution exists";
        }
    }
}

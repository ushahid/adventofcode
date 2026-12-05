using MoreLinq;
namespace AdventOfCode.Days;


public interface Operation
{
    public int Run(int val);
}

public class Append(int Key) : Operation
{
    public int Run(int val)
    {
        return int.Parse(val.ToString() + Key.ToString());
    }
}
public class Multiply(int Key) : Operation
{
    public int Run(int val)
    {
        return val * Key;
    }
}
public class Divide(int Key) : Operation
{
    public int Run(int val)
    {
        return val / Key;
    }
}
public class Replace(char ToReplace, char Replacement) : Operation
{
    public int Run(int val)
    {
        return int.Parse(val.ToString().Replace(ToReplace, Replacement));
    }
}
public class Octal() : Operation
{
    public int Run(int val)
    {
        return int.Parse(Convert.ToString(val, 8));
    }
}
public class Backspace() : Operation
{
    public int Run(int val)
    {
        if (val < 10) {
            return 0;
        }
        var res = val.ToString()[..^1];
        return res == "" ? 0 : int.Parse(res);
    }
}


[Day(5)]
public sealed class Day05 : ISolver
{
    public static Operation[] ParseInput(string input)
    {
        Operation[] ops = [];
        foreach(var val in input.Split(" "))
        {
            var inp = val.Trim().Substring(1, val.Length - 2);
            if (inp == "bksp")
            {
                ops = [.. ops, new Backspace()];
            } else if (inp == "oct")
            {
                ops = [.. ops, new Octal()];
            } else if (inp.StartsWith('*'))
            {
                var num = int.Parse(inp.Substring(1, inp.Length - 1));
                ops = [.. ops, new Multiply(num)];
            } else if (inp.StartsWith('/'))
            {
                var num = int.Parse(inp.Substring(1, inp.Length - 1));
                ops = [.. ops, new Divide(num)];
            } else if (inp.Contains("->"))
            {
                var slices = inp.Split("->");
                var tr = slices[0].ToCharArray()[0];
                var rep = slices[1].ToCharArray()[0];
                ops = [.. ops, new Replace(tr, rep)];
            } else
            {
                ops = [.. ops, new Append(int.Parse(inp))];
            }
        }
        return ops;
    }
    public string PartOne(string input)
    {
        var ops = ParseInput(input);
        var results = new HashSet<int>();
        for (int i = 0; i < 3; i++)
        {
            var perms = Enumerable.Range(0, i + 1)
                        .Aggregate(
                            Enumerable.Repeat(Enumerable.Empty<Operation>(), 1),
                            (acc, _) => acc.SelectMany(seq => ops, (seq, op) => seq.Append(op))
                        );
            foreach(var perm in perms)
            {
                var result = 0;
                foreach (var op in perm)
                {
                    result = op.Run(result);
                }
                results.Add(result);
            }
        }
        return results.Sum().ToString();
    }

    public string PartTwo(string input)
    {
        var ops = ParseInput(input);
        var visited = new HashSet<int> { 0 };
        var queue = new Queue<int>();
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var op in ops)
            {
                var next = op.Run(current);
                if (next >= 0 && next <= 9999 && visited.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }
        return visited.Sum().ToString();
    }
}

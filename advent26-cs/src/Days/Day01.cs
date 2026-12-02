namespace AdventOfCode.Days;

[Day(1)]
public sealed class Day01 : ISolver
{
    public string PartOne(string input)
    {
        long sum = 0;
        foreach (ReadOnlySpan<char> line in input.AsSpan().EnumerateLines())
        {
            if (!line.IsEmpty)
            {
                sum += long.Parse(line);
            }
        }
        return sum.ToString();
    }

    public string PartTwo(string input)
    {
        long sum = 0;
        foreach (ReadOnlySpan<char> line in input.AsSpan().EnumerateLines())
        {
            if (!line.IsEmpty)
            {
                sum += long.Parse(line);
            }
        }
        return sum.ToString();
    }
}
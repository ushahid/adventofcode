namespace AdventOfCode.Days.Day01;

[Day(1)]
public sealed class Day01 : ISolver
{
public string PartOne(string input) => Solve(input, descending: true);

    public string PartTwo(string input) => Solve(input, descending: false);

    private static string Solve(string input, bool descending)
    {
        var groups = input
            .Split('\n')
            .Select(int.Parse)
            .GroupBy(value => value);

        var ordered = descending
            ? groups.OrderByDescending(g => g.Count())
            : groups.OrderBy(g => g.Count());

        var topThree = ordered
            .Select(g => g.Key)
            .Take(3)
            .ToArray();

        return (topThree[0] * topThree[1] * topThree[2]).ToString();
    }
}
namespace AdventOfCode.Days.Day04;

[Day(4)]
public sealed class Day04 : ISolver
{
    private static bool MatchPattern(string input, int length)
    {
        for (var rem = 0; rem < length; rem++)
        {
            char? ch = null;
            for (var idx = rem; idx < input.Length; idx += length)
            {
                if (input[idx] == '?')
                    continue;
                if (ch is null)
                    ch = input[idx];
                else if (ch != input[idx])
                    return false;
            }
        }
        return true;
    }

    public string PartOne(string input)
    {
        var lines = input.Split("\n");
        var total = 0;
        foreach (var line in lines)
        {
            var i = 1;
            while (i < line.Length)
            {
                if (MatchPattern(line, i))
                    break;
                i++;
            }
            total += i;
        }
        return total.ToString();
    }

    public string PartTwo(string input)
    {
        var line = input.Replace("\n", "");
        var i = 1;
        while (i < line.Length)
        {
            if (MatchPattern(line, i))
                break;
            i++;
        }
        return i.ToString();
    }
}

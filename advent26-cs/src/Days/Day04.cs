using System.ComponentModel.DataAnnotations;

namespace AdventOfCode.Days;

[Day(4)]
public sealed class Day04 : ISolver
{
    private static bool MatchPattern(string input, int length)
    {
        for (var remainder = 0; remainder < length; remainder++)
        {
            char? expected = null;
            for (var idx = remainder; idx < input.Length; idx += length)
            {
                if (input[idx] == '?')
                    continue;
                if (expected is null)
                    expected = input[idx];
                else if (expected != input[idx])
                    return false;
            }
        }
        return true;
    }

    public string PartOne(string input)
    {
        var lines = input.Split("\n");
        var total = 0;
        foreach(var line in lines)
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

namespace AdventOfCode.Days.Day08;

public record PassParameters(string Seed, long Start, int Length);


[Day(8)]
public sealed class Day08 : ISolver
{
    private static PassParameters ParseInput(string input)
    {
        var lines = input.Split("\n");
        var seed = lines[0].Split(" ")[^1];
        var start = int.Parse(lines[1].Split(" ")[^1]);
        var length = int.Parse(lines[2].Split(" ")[^1]);
        return new PassParameters(seed, start, length);
    }
    public string PartOne(string input)
    {
        var passParams = ParseInput(input);
        var str = passParams.Seed;
        var step = 0;
        while (str.Length < passParams.Start + passParams.Length)
        {
            var slice = str.Substring(step, step + 1);
            str += new string([.. slice.Reverse()]);
            step++;
        }
        int start_idx = (int) passParams.Start - 1;
        return str[start_idx..(start_idx + passParams.Length)];
    }

    private static char GetLetterN(long n, string Seed)
    {
        while (n > Seed.Length)
        {
            n -= Seed.Length;
            long chunkLength = (long)Math.Round(Math.Sqrt(2.0 * n));
            n = chunkLength * (chunkLength + 1) / 2 - n + chunkLength;
        }
        return Seed[(int) n - 1];
    }

    public string PartTwo(string input)
    {
        var oldParams = ParseInput(input);
        var passParams = oldParams with {Start = oldParams.Start + 100000000000000};
        char[] pass = [];
        for(long i = passParams.Start; i < passParams.Start + passParams.Length; i++)
        {
            pass = [.. pass, GetLetterN(i, passParams.Seed)];
        }
        return new string(pass);
    }
}

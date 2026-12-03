namespace AdventOfCode.Days;
using System.Linq;

[Day(3)]
public sealed class Day03 : ISolver
{
    public string PartOne(string input)
    {
        var total = 0;
        var lines = input.Split("\n");
        var numRows = lines.Length;
        var numCols = lines[0].Length;
        for (var row = 0; row < numRows; row++)
        {
            int[] idxs = lines[row]
                .Select((c, i) => new { c, i })
                .Where(x => x.c == '#')
                .Select(x => x.i)
                .ToArray();
            for (int i = 0; i < idxs.Length; i++)
            {
                for (int j = i + 1; j < idxs.Length; j++)
                {
                    var colFirst = idxs[i];
                    var colSecond = idxs[j];
                    var diff = colSecond - colFirst;
                    var rowSecond = row + diff;
                    if (rowSecond < numRows && lines[rowSecond][colFirst] == '#' && lines[rowSecond][colSecond] == '#')
                        total++;
                }
            }
        }
       return total.ToString();
    }

    public string PartTwo(string input)
    {
        throw new NotImplementedException();
    }
}

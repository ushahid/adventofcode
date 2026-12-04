namespace AdventOfCode.Days;
using System.Linq;
using Microsoft.VisualBasic;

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
                    if (    rowSecond < numRows &&
                            lines[rowSecond][colFirst] == '#' &&
                            lines[rowSecond][colSecond] == '#')
                        total++;
                }
            }
        }
       return total.ToString();
    }

    public string PartTwo(string input)
    {
        var total = 0;
        var lines = input.Split("\n");
        var numRows = lines.Length;
        var numCols = lines[0].Length;
        for (var row = 0; row < numRows; row++)
        {
            for (var col = 0; col < numCols; col++)
            {
                if (lines[row][col] == '#')
                {
                    for (var or = row; or < numRows; or++)
                    {
                        for (var oc = col + 1; oc < numCols; oc++)
                        {
                            if (lines[or][oc] == '#')
                            {
                                var dr = or - row;
                                var dc = oc - col;
                                var c1c = oc - dr;
                                var c1r = or + dc;
                                var c2c = col - dr;
                                var c2r = row + dc;
                                if (c1c >= 0 && c1r < numRows && c2c >= 0 && c2r < numRows && lines[c1r][c1c] == '#' && lines[c2r][c2c] == '#')
                                {
                                    total++;
                                } 
                            }
                        }
                    }                    
                }
            }
        }
        return total.ToString();
    }
}

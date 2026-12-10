using System.Numerics;

namespace AdventOfCode.Days.Day09;

[Day(9)]
public sealed class Day09 : ISolver
{
    private const int Up = 1, Right = 2, Down = 4, Left = 8;
    private static readonly int[] Dr = { -1, 0, 1, 0 };
    private static readonly int[] Dc = { 0, 1, 0, -1 };
    private static readonly int[] Bit = { Up, Right, Down, Left };
    private static readonly int[] Shapes = { Up | Down, Left | Right, Down | Right, Down | Left, Up | Right, Up | Left };

    private static string[] ParseInput(string input) =>
        input.Split('\n');

    private static char MaskToTile(int mask) => mask switch
    {
        Up | Down => '|',
        Left | Right => '-',
        Down | Right => 'F',
        Down | Left => '7',
        Up | Right => 'L',
        Up | Left => 'J',
        _ => '.'
    };

    private static long BaseTime(char tile) => tile switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };

    private static int Pop(int mask) => BitOperations.PopCount((uint)mask);

    private static int[,] CloneGrid(int[,] grid) => (int[,])grid.Clone();

    private static bool TryStep(int rows, int cols, int r, int c, int dir, out int nr, out int nc)
    {
        nr = r + Dr[dir];
        nc = c + Dc[dir];
        return (uint)nr < (uint)rows && (uint)nc < (uint)cols;
    }

    private static int FindNextDir(int[,] allowed, int r, int c, int excludeDir)
    {
        for (int d = 0; d < 4; d++)
        {
            if (d != excludeDir && (allowed[r, c] & Bit[d]) != 0)
                return d;
        }
        return -1;
    }

    private static int GetForcedMask(int[,] allowed, int rows, int cols, int r, int c)
    {
        int forced = 0;
        for (int d = 0; d < 4; d++)
        {
            if (!TryStep(rows, cols, r, c, d, out int nr, out int nc)) continue;
            int opp = Bit[d ^ 2];
            if (Pop(allowed[nr, nc]) == 2 && (allowed[nr, nc] & opp) != 0)
                forced |= Bit[d];
        }
        return forced;
    }

    private static long Score(int[,] allowed)
    {
        int rows = allowed.GetLength(0), cols = allowed.GetLength(1);
        long total = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (Pop(allowed[r, c]) != 2) continue;
                long time = BaseTime(MaskToTile(allowed[r, c]));
                if (time > 0)
                    total += time * (1L + r + 1000L * c);
            }
        }
        return total;
    }

    private static int[,] BuildGrid(string[] lines, out int nodeCount)
    {
        int rows = lines.Length, cols = lines[0].Length;
        var allowed = new int[rows, cols];
        nodeCount = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = lines[r][c];
                if (ch == '#') continue;
                nodeCount++;

                allowed[r, c] = ch switch
                {
                    '|' => Up | Down,
                    '-' => Left | Right,
                    'F' => Down | Right,
                    '7' => Down | Left,
                    'L' => Up | Right,
                    'J' => Up | Left,
                    _ => Up | Right | Down | Left
                };
            }
        }
        return allowed;
    }

    private static (int endR, int endC, int len, bool closed) WalkForcedChain(
        int[,] allowed, int rows, int cols, int startR, int startC, int startDir)
    {
        int r = startR, c = startC, len = 1;
        if (!TryStep(rows, cols, r, c, startDir, out int nr, out int nc))
            return (r, c, len, false);

        int prevDir = startDir ^ 2;
        r = nr;
        c = nc;
        len++;

        while (Pop(allowed[r, c]) == 2)
        {
            if (r == startR && c == startC)
                return (r, c, len - 1, true);

            int nextDir = FindNextDir(allowed, r, c, prevDir);
            if (nextDir < 0 || !TryStep(rows, cols, r, c, nextDir, out nr, out nc))
                break;

            r = nr;
            c = nc;
            prevDir = nextDir ^ 2;
            len++;
        }

        return (r, c, len, false);
    }

    private static bool Propagate(int[,] allowed, int nodeCount, bool pruneSubLoops)
    {
        int rows = allowed.GetLength(0), cols = allowed.GetLength(1);
        bool changed;

        do
        {
            changed = false;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int mask = allowed[r, c];
                    if (mask == 0) continue;

                    for (int d = 0; d < 4; d++)
                    {
                        if ((mask & Bit[d]) == 0) continue;
                        int opp = Bit[d ^ 2];
                        if (!TryStep(rows, cols, r, c, d, out int nr, out int nc) || (allowed[nr, nc] & opp) == 0)
                        {
                            mask &= ~Bit[d];
                            changed = true;
                        }
                    }

                    int forced = GetForcedMask(allowed, rows, cols, r, c);
                    if (Pop(mask) < 2 || Pop(forced) > 2 || (forced & ~mask) != 0)
                        return false;

                    if (Pop(forced) == 2 && mask != forced)
                    {
                        mask = forced;
                        changed = true;
                    }
                    if (pruneSubLoops && Pop(forced) == 1)
                    {
                        int fDir = 0;
                        while ((forced & Bit[fDir]) == 0) fDir++;

                        var (endR, endC, len, closed) = WalkForcedChain(allowed, rows, cols, r, c, fDir);
                        if (closed && len < nodeCount)
                            return false;

                        if (!closed && len < nodeCount)
                        {
                            for (int d = 0; d < 4; d++)
                            {
                                if ((mask & Bit[d]) != 0 &&
                                    TryStep(rows, cols, r, c, d, out int nr, out int nc) &&
                                    nr == endR && nc == endC)
                                {
                                    mask &= ~Bit[d];
                                    changed = true;
                                }
                            }
                        }
                    }

                    allowed[r, c] = mask;
                }
            }
        } while (changed);

        return true;
    }

    private static bool ValidateLoop(int[,] allowed, int nodeCount, bool requireComplete)
    {
        int rows = allowed.GetLength(0), cols = allowed.GetLength(1);
        var seen = new bool[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (seen[r, c] || Pop(allowed[r, c]) != 2) continue;

                int cr = r, cc = c, prevDir = -1, len = 0;
                while (true)
                {
                    seen[cr, cc] = true;
                    len++;

                    int nextDir = FindNextDir(allowed, cr, cc, prevDir);
                    if (nextDir < 0 || !TryStep(rows, cols, cr, cc, nextDir, out int nr, out int nc))
                        break;

                    cr = nr;
                    cc = nc;
                    prevDir = nextDir ^ 2;

                    if (Pop(allowed[cr, cc]) != 2) break;
                    if (cr == r && cc == c)
                    {
                        if (len < nodeCount) return false;
                        if (requireComplete) return len == nodeCount;
                        break;
                    }
                }
            }
        }

        return !requireComplete;
    }

    private static bool Solve(int[,] allowed, int nodeCount)
    {
        if (!Propagate(allowed, nodeCount, pruneSubLoops: true) || !ValidateLoop(allowed, nodeCount, requireComplete: false))
            return false;

        int rows = allowed.GetLength(0), cols = allowed.GetLength(1);
        int br = -1, bc = -1, bestScore = int.MaxValue;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int bits = Pop(allowed[r, c]);
                if (bits <= 2) continue;

                int forcedCount = Pop(GetForcedMask(allowed, rows, cols, r, c));
                int heuristic = bits * 10 - forcedCount * 3;
                if (heuristic < bestScore)
                {
                    bestScore = heuristic;
                    br = r;
                    bc = c;
                }
            }
        }

        if (br < 0)
            return ValidateLoop(allowed, nodeCount, requireComplete: true);

        foreach (int shape in Shapes)
        {
            if ((shape & ~allowed[br, bc]) != 0) continue;

            var next = CloneGrid(allowed);
            next[br, bc] = shape;

            if (Solve(next, nodeCount))
            {
                Array.Copy(next, allowed, allowed.Length);
                return true;
            }
        }

        return false;
    }

    public string PartOne(string input)
    {
        var allowed = BuildGrid(ParseInput(input), out _);
        Propagate(allowed, 0, pruneSubLoops: false);
        return Score(allowed).ToString();
    }

    public string PartTwo(string input)
    {
        var allowed = BuildGrid(ParseInput(input), out int nodeCount);
        Solve(allowed, nodeCount);
        return Score(allowed).ToString();
    }
}
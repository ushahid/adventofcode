namespace AdventOfCode.Days.Day11;

[Day(11)]
public sealed class Day11 : ISolver
{
    private enum OpType { Add, SubtractFrom }
    private enum CondOp { None, LessThan, GreaterThan }

    private readonly record struct Instruction(OpType Op, long Operand, CondOp Condition, long Threshold);

    private readonly record struct Range(long Min, long Max)
    {
        public bool IsValid => Min <= Max;
        public long Length => IsValid ? Max - Min + 1 : 0;

        public Range Intersect(long min, long max) => new(Math.Max(Min, min), Math.Min(Max, max));
    }

    public string PartOne(string input)
    {
        var instructions = Parse(input);
        long acc = 2026;

        foreach (var inst in instructions)
        {
            if (ConditionMet(acc, inst))
            {
                acc = Apply(acc, inst);
            }
        }

        return acc.ToString();
    }

    public string PartTwo(string input)
    {
        var instructions = Parse(input);
        var ranges = new List<Range> { new(2026, 2026) };

        for (int i = instructions.Count - 1; i >= 0; i--)
        {
            var inst = instructions[i];
            var nextRanges = new List<Range>();

            foreach (var range in ranges)
            {
                if (inst.Condition == CondOp.None)
                {
                    nextRanges.Add(Invert(range, inst));
                    continue;
                }

                // Instruction executed, must satisfy
                var preExecuted = Invert(range, inst);
                var validExecuted = ApplyConditionConstraint(preExecuted, inst.Condition, inst.Threshold, true);
                if (validExecuted.IsValid)
                {
                    nextRanges.Add(validExecuted);
                }

                // Instruction skipped, must violate
                var validSkipped = ApplyConditionConstraint(range, inst.Condition, inst.Threshold, false);
                if (validSkipped.IsValid)
                {
                    nextRanges.Add(validSkipped);
                }
            }

            ranges = MergeRanges(nextRanges);
        }

        return ranges.Sum(r => r.Length).ToString();
    }

    private static List<Instruction> Parse(string input)
    {
        var list = new List<Instruction>();

        foreach (var rawLine in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = rawLine.Split(" if ", 2, StringSplitOptions.TrimEntries);
            var instTokens = parts[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var (op, operand) = instTokens[2] == "acc" && instTokens[3] == "+"
                ? (OpType.Add, long.Parse(instTokens[4]))
                : instTokens[3] == "-" && instTokens[4] == "acc"
                    ? (OpType.SubtractFrom, long.Parse(instTokens[2]))
                    : throw new FormatException($"Unsupported instruction: {parts[0]}");

            var (cond, threshold) = (CondOp.None, 0L);
            if (parts.Length == 2)
            {
                var condTokens = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                cond = condTokens[1] switch
                {
                    "<" => CondOp.LessThan,
                    ">" => CondOp.GreaterThan,
                    _ => throw new FormatException($"Unknown operator: {condTokens[1]}")
                };
                threshold = long.Parse(condTokens[2]);
            }

            list.Add(new Instruction(op, operand, cond, threshold));
        }

        return list;
    }

    private static bool ConditionMet(long acc, Instruction inst) => inst.Condition switch
    {
        CondOp.None => true,
        CondOp.LessThan => acc < inst.Threshold,
        CondOp.GreaterThan => acc > inst.Threshold,
        _ => false
    };

    private static long Apply(long acc, Instruction inst) => inst.Op switch
    {
        OpType.Add => acc + inst.Operand,
        OpType.SubtractFrom => inst.Operand - acc,
        _ => acc
    };

    // Both operations are bijections over integers:
    // - Inverse of (acc' = acc + X) is (acc = acc' - X)
    // - Inverse of (acc' = X - acc) is (acc = X - acc'), which is self-inverse and reverses interval bounds
    private static Range Invert(Range after, Instruction inst) => inst.Op switch
    {
        OpType.Add => new(after.Min - inst.Operand, after.Max - inst.Operand),
        OpType.SubtractFrom => new(inst.Operand - after.Max, inst.Operand - after.Min),
        _ => after
    };

    private static Range ApplyConditionConstraint(Range r, CondOp cond, long threshold, bool mustHold) => (cond, mustHold) switch
    {
        (CondOp.LessThan, true) => r.Intersect(long.MinValue, threshold - 1),
        (CondOp.LessThan, false) => r.Intersect(threshold, long.MaxValue),
        (CondOp.GreaterThan, true) => r.Intersect(threshold + 1, long.MaxValue),
        (CondOp.GreaterThan, false) => r.Intersect(long.MinValue, threshold),
        _ => r
    };

    private static List<Range> MergeRanges(List<Range> ranges)
    {
        if (ranges.Count <= 1) return ranges;

        ranges.Sort((a, b) => a.Min.CompareTo(b.Min));
        var merged = new List<Range> { ranges[0] };

        for (int i = 1; i < ranges.Count; i++)
        {
            var last = merged[^1];
            var current = ranges[i];

            if (current.Min <= last.Max + 1)
            {
                merged[^1] = new Range(last.Min, Math.Max(last.Max, current.Max));
            }
            else
            {
                merged.Add(current);
            }
        }

        return merged;
    }
}
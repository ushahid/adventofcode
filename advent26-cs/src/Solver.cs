namespace AdventOfCode;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class DayAttribute(int day) : Attribute
{
    public int Day { get; } = day;
}

public interface ISolver
{
    string PartOne(string input);
    string PartTwo(string input);
}

public static class PuzzleInput
{
    public static string Load(int day, string? customPath = null)
    {
        string path = customPath ?? Path.Combine("inputs", $"day{day:D2}.txt");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Missing input file: {path}", path);
        }

        return File.ReadAllText(path)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .TrimEnd('\n');
    }
}
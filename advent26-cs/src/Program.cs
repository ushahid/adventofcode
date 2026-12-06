using System.Diagnostics;
using System.Reflection;
using AdventOfCode;

Dictionary<int, Func<ISolver>> solvers = [];
Type solverType = typeof(ISolver);

foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
{
    if (type is not { IsClass: true, IsAbstract: false } || !type.IsAssignableTo(solverType))
    {
        continue;
    }

    DayAttribute attr = type.GetCustomAttribute<DayAttribute>()
        ?? throw new InvalidOperationException($"{type.Name} is missing [Day(n)].");

    solvers[attr.Day] = () => (ISolver)Activator.CreateInstance(type)!;
}

if (solvers.Count == 0)
{
    Console.Error.WriteLine("No solvers found.");
    return 1;
}

int? dayArg = null;
int? partArg = null;
string? inputArg = null;
bool runAll = false;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "-a" or "--all":
            runAll = true;
            break;
        case "-d" or "--day" when i + 1 < args.Length && int.TryParse(args[++i], out int d):
            dayArg = d;
            break;
        case "-p" or "--part" when i + 1 < args.Length && int.TryParse(args[++i], out int p) && p is 1 or 2:
            partArg = p;
            break;
        case "-i" or "--input" when i + 1 < args.Length:
            inputArg = args[++i];
            break;
        case not null when int.TryParse(args[i], out int posDay):
            dayArg = posDay;
            break;
        case "-h" or "--help":
            Console.WriteLine("Usage: dotnet run -- [day] [-p 1|2] [-i path] [-a]");
            return 0;
        default:
            Console.Error.WriteLine($"Unknown argument: {args[i]}");
            return 1;
    }
}

try
{
    IEnumerable<int> daysToRun = runAll
        ? solvers.Keys.Order()
        : [dayArg ?? solvers.Keys.Max()];

    foreach (int day in daysToRun)
    {
        if (!solvers.TryGetValue(day, out Func<ISolver>? factory))
        {
            Console.Error.WriteLine($"Day {day:D2} not implemented.");
            return 1;
        }

        string input = PuzzleInput.Load(day, runAll ? null : inputArg);
        ISolver solver = factory();

        Console.WriteLine($"========== Day {day:D2} ==========");
        if (partArg is null or 1)
        {
            RunTimed("Part 1", () => solver.PartOne(input));
        }
        if (partArg is null or 2)
        {
            RunTimed("Part 2", () => solver.PartTwo(input));
        }
    }

    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.Message);
    Console.WriteLine(ex.StackTrace); 
    return 1;
}

static void RunTimed(string label, Func<string> action)
{
    long start = Stopwatch.GetTimestamp();
    string result = action();
    double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    Console.WriteLine($"  {label}: {result} ({ms:F3} ms)");
}
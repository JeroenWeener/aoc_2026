namespace AdventOfCode;

class Program
{
    static void Main(string[] args)
    {
        string dayNumber = ParseDayNumber(args);

        ISolver solver = SolverFactory.Create(dayNumber);

        string[] input = ReadInput(dayNumber);

        object solution1 = solver.Part1(input);
        object solution2 = solver.Part2(input);

        PrintSolutions(dayNumber, solution1, solution2);
    }

    static string ParseDayNumber(string[] args)
    {
        if (args.Length != 1 || !int.TryParse(args[0], out int day) || day < 1)
        {
            throw new ArgumentException("Usage: dotnet run --project AdventOfCode <day>");
        }

        return day.ToString("D2");
    }

    static string[] ReadInput(string dayNumber)
    {
        return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{dayNumber}.input.txt"));
    }

    static void PrintSolutions(string dayNumber, object solution1, object solution2)
    {
        Console.WriteLine($"Day {dayNumber}");
        Console.WriteLine($"Part 1: {solution1}");
        Console.WriteLine($"Part 2: {solution2}");
    }
}

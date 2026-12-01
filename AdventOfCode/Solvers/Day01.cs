namespace AdventOfCode;

public class Day01 : ISolver
{
    public object Part1(string[] input)
    {
        return input
          .CountBy(int.Parse)
          .OrderByDescending(idFrequency => idFrequency.Value)
          .Select(idFrequency => idFrequency.Key)
          .Take(3)
          .Aggregate((product, id) => product * id);
    }

    public object Part2(string[] input)
    {
        return input
          .CountBy(int.Parse)
          .OrderBy(idFrequency => idFrequency.Value)
          .Select(idFrequency => idFrequency.Key)
          .Take(3)
          .Aggregate((product, id) => product * id);
    }
}

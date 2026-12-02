namespace AdventOfCode;

using System.Numerics;

public class Day01 : ISolver
{
    public object Part1(string[] input) => input
      .ParseIds()
      .DistinctOrderedByFrequency()
      .Take(3)
      .Product();

    public object Part2(string[] input) => input
      .ParseIds()
      .DistinctOrderedByFrequency()
      .TakeLast(3)
      .Product();
}

file static class EnumerableExtensions
{
    extension(IEnumerable<string> xs)
    {
        public IEnumerable<int> ParseIds() => xs
          .Select(int.Parse);
    }

    extension<T>(IEnumerable<T> xs) where T : notnull
    {
        public IEnumerable<T> DistinctOrderedByFrequency() => xs
          .CountBy(x => x)
          .OrderBy(xFreq => -xFreq.Value)
          .Select(xFreq => xFreq.Key);
    }

    extension<T>(IEnumerable<T> ns) where T : INumber<T>
    {
        public T Product() => ns
          .Aggregate((product, n) => product * n);
    }
}

namespace AdventOfCode;

public class Day01 : ISolver
{
    public object Part1(string[] input)
    {
        return CreateFrequencyDictionary(input)
            .OrderBy(w => w.Value)
            .Reverse()
            .Select(w => w.Key)
            .Take(3)
            .Select(int.Parse)
            .Aggregate((a, b) => a * b);
    }

    public object Part2(string[] input)
    {
        return CreateFrequencyDictionary(input)
            .OrderBy(w => w.Value)
            .Select(w => w.Key)
            .Take(3)
            .Select(int.Parse)
            .Aggregate((a, b) => a * b);
    }

    static Dictionary<T, int> CreateFrequencyDictionary<T>(T[] items) where T : notnull
    {
        Dictionary<T, int> frequencies = [];

        foreach (T item in items)
        {
            if (frequencies.ContainsKey(item))
            {
                frequencies[item]++;
            }
            else
            {
                frequencies[item] = 1;
            }
        }

        return frequencies;
    }
}

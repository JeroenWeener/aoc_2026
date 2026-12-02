namespace AdventOfCode.Tests;

public class Day01Tests
{
    static readonly string[] _exampleInput = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """.Split(["\r\n", "\n"], StringSplitOptions.None);

    readonly Day01 _solver = new();

    [Fact]
    public void Part1_ReturnsProductOfThreeMostFrequentIds()
    {
        var result = _solver.Part1(_exampleInput);

        Assert.Equal(57 * 43 * 76, result);
    }

    [Fact]
    public void Part2_ReturnsProductOfThreeLeastFrequentIds()
    {
        var result = _solver.Part2(_exampleInput);

        Assert.Equal(55 * 45 * 78, result);
    }
}

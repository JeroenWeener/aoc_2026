using AdventOfCode;

namespace AdventOfCode.Tests;

public class Day01Tests
{
    private readonly string[] ExampleInput = """
        example input
        """.ReplaceLineEndings("\n").Split('\n');

    private readonly Day01 _solver = new();

    [Fact]
    public void Part1_Example()
    {
        var result = _solver.Part1(ExampleInput);

        Assert.Equal(42, result);
    }

    [Fact]
    public void Part2_Example()
    {
        var result = _solver.Part2(ExampleInput);

        Assert.Equal(123, result);
    }
}

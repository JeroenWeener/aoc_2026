namespace AdventOfCode.Tests;

public class Day01Tests
{
    private readonly string[] ExampleInput = """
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
        """.ReplaceLineEndings("\n").Split('\n');

    private readonly Day01 _solver = new();

    [Fact]
    public void Part1_Example()
    {
        var result = _solver.Part1(ExampleInput);

        Assert.Equal(186276, result);
    }

    [Fact]
    public void Part2_Example()
    {
        var result = _solver.Part2(ExampleInput);

        Assert.Equal(193050, result);
    }
}

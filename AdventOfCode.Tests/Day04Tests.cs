namespace AdventOfCode.Tests;

public class Day04Tests
{
    readonly Day04 _solver = new();

    [Theory]
    [InlineData(
        new string[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        },
        16
    )]
    public void Part1_ReturnsFewestInstructionsRequired(string[] input, int expectedInstructionCount)
    {
        var result = _solver.Part1(input);
        Assert.Equal(expectedInstructionCount, result);
    }

    [Theory]
    [InlineData(
        new string[]
        {
            "rro??",
            "?g",
            "?g???",
            "??r?????",
            "??g?",
            "??",
            "yy?v?o",
            "???v",
            "b?g??",
            "?y??v?or",
            "????r?o",
            "??",
            "?????",
            "?r??v?r",
        },
        16
    )]
    public void Part2_ReturnsFewestInstructionsRequired(string[] input, int expectedInstructionCount)
    {
        var result = _solver.Part2(input);
        Assert.Equal(expectedInstructionCount, result);
    }
}

public class BarcodeTests
{
    [Fact]
    public void Squash_WithoutSegments_ReturnsEmptyBarcode()
    {
        var result = Barcode.Squash([]);
        Assert.Equal("", result);
    }

    [Fact]
    public void Squash_WithSingleSegment_ReturnsSegmentAsBarcode()
    {
        var result = Barcode.Squash(["a"]);
        Assert.Equal("a", result);
    }

    [Fact]
    public void Squash_WithFullyOverlappingSegments_ReturnsSegmentAsBarcode()
    {
        string[] segments = [
            "a",
            "a",
        ];
        var result = Barcode.Squash(segments);

        Assert.Equal("a", result);
    }

    [Fact]
    public void Squash_UnreadableSegments_ReturnsUnreadableBarcode()
    {
        string[] segments = [
            "?",
            "?",
        ];
        var result = Barcode.Squash(segments);

        Assert.Equal("?", result);
    }

    [Fact]
    public void Squash_UnreadableAndUniqueSegments_ReturnsUniqueBarcode()
    {
        string[] segments = [
            "a",
            "?",
        ];
        var result = Barcode.Squash(segments);

        Assert.Equal("a", result);
    }

    [Fact]
    public void Squash_DistinctSegments_ReturnsNull()
    {
        string[] segments = [
            "a",
            "b",
        ];
        var result = Barcode.Squash(segments);

        Assert.Null(result);
    }

    [Fact]
    public void Squash_ComplexOverlappingSegments_ReturnsSquashedBarcode()
    {
        string[] segments = [
            "ab?",
            "?ba",
        ];
        var result = Barcode.Squash(segments);

        Assert.Equal("aba", result);
    }
}

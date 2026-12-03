namespace AdventOfCode.Tests;

public class Day03Tests
{
    readonly Day03 _solver = new();

    [Theory]
    [InlineData(
        new string[]
        {
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            ".#..#",
            ".....",
            ".....",
            ".#..#",
            ".....",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            ".....",
            ".....",
            ".##..",
            ".##..",
            ".....",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            "#..#",
            ".##.",
            ".##.",
            "#..#",
        },
        2
    )]
    [InlineData(
        new string[]
        {
            "#...#",
            ".....",
            "..#.#",
            ".....",
            "#.#.#",
        },
        2
    )]
    [InlineData(
        new string[]
        {
            "#...#..",
            ".......",
            "..#...#",
            ".......",
            "#...#..",
            ".......",
            "..#...#",
        },
        2
    )]
    [InlineData(
        new string[]
        {
            ".##..",
            ".##.#",
            ".....",
            "#.##.",
            "..##.",
        },
        2
    )]
    [InlineData(
        new string[]
        {
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#",
        },
        5
    )]
    [InlineData(
        new string[]
        {
            "#####",
            "#####",
            "#####",
            "#####",
            "#####",
        },
        30
    )]
    public void Part1_ReturnsGridAlignedSquareCount(string[] forestMap, int expectedSquareCount)
    {
        var result = _solver.Part1(forestMap);
        Assert.Equal(expectedSquareCount, result);
    }

    [Theory]
    [InlineData(
        new string[]
        {
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            ".#...",
            "....#",
            ".....",
            "#....",
            "...#.",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            "..#..",
            ".....",
            "#...#",
            ".....",
            "..#..",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            "....#..",
            ".......",
            "#......",
            ".......",
            "......#",
            ".......",
            "..#....",
        },
        1
    )]
    [InlineData(
        new string[]
        {
            "#..#..#",
            ".......",
            ".......",
            "#..#..#",
            ".......",
            ".......",
            "#..#..#",
        },
        6
    )]
    [InlineData(
        new string[]
        {
            "..#....",
            "....#..",
            ".#....#",
            "...#...",
            "#....#.",
            "..#....",
            "....#..",
        },
        6
    )]
    [InlineData(
        new string[]
        {
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#",
        },
        5
    )]
    [InlineData(
        new string[]
        {
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
        },
        196
    )]
    public void Part2_ReturnsUnalignedSquareCount(string[] forestMap, int expectedSquareCount)
    {
        var result = _solver.Part2(forestMap);
        Assert.Equal(expectedSquareCount, result);
    }
}

public class GridAlignedProtocolTests
{
    [Fact]
    public void CountSquares_WithEmptyForest_ReturnsZero()
    {
        var forest = Forest.FromForestMap([]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountSquares_WithTreesInCorners_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            "#..#",
            "....",
            "....",
            "#..#",
        ]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountSquares_WithGroupedTrees_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            "....",
            ".##.",
            ".##.",
            "....",
        ]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Theory]
    [InlineData([
        "#.",
        "..",
    ])]
    [InlineData([
        "#.",
        ".#",
    ])]
    [InlineData([
        "##",
        "#.",
    ])]
    public void CountSquares_WithTreesButNoSquares_ReturnsZero(params string[] forestMap)
    {
        var forest = Forest.FromForestMap(forestMap);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountSquares_WithUnalignedSquare_ReturnsZero()
    {
        var forest = Forest.FromForestMap([
            ".#.",
            "#.#",
            ".#.",
        ]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountSquares_WithOneSquare_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#",
        ]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountSquares_WithTreesInRectangle_ReturnsZero()
    {
        var forest = Forest.FromForestMap([
            "#.#",
            "#.#"
        ]);
        var protocol = new GridAlignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }
}
public class UnalignedProtocolTests
{
    [Fact]
    public void CountSquares_WithEmptyForest_ReturnsZero()
    {
        var forest = Forest.FromForestMap([]);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountSquares_WithTreesInCorners_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            "#..#",
            "....",
            "....",
            "#..#",
        ]);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountSquares_WithGroupedTrees_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            "....",
            ".##.",
            ".##.",
            "....",
        ]);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Theory]
    [InlineData([
        "#.",
        "..",
    ])]
    [InlineData([
        "#.",
        ".#",
    ])]
    [InlineData([
        "##",
        "#.",
    ])]
    public void CountSquares_WithTreesButNoSquares_ReturnsZero(params string[] forestMap)
    {
        var forest = Forest.FromForestMap(forestMap);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountSquares_WithUnalignedSquare_ReturnsOne()
    {
        var forest = Forest.FromForestMap([
            ".#.",
            "#.#",
            ".#.",
        ]);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountSquares_WithTreesInRectangle_ReturnsZero()
    {
        var forest = Forest.FromForestMap([
            "#.#",
            "#.#"
        ]);
        var protocol = new UnalignedProtocol(forest);
        var result = protocol.CountSquares();

        Assert.Equal(0, result);
    }
}

public class ForestTests
{
    [Fact]
    public void FromForestMap_WithUnbalancedMap_ThrowsArgumentException()
    {
        var unbalancedMap = new string[]{
            "...",
            "..",
        };

        Assert.Throws<ArgumentException>(() => Forest.FromForestMap(unbalancedMap));
    }

    [Fact]
    public void FromForestMap_WithUnexpectedCharacter_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Forest.FromForestMap([","]));
    }

    [Fact]
    public void FromForestMap_WithValidMap_CreatesForestWithMatchingSize()
    {
        var forest = Forest.FromForestMap([
            "#..",
            ".#.",
        ]);

        Assert.Equal(2, forest.Height);
        Assert.Equal(3, forest.Width);
    }

    [Fact]
    public void IsTree_OutsideBounds_ReturnsFalse()
    {
        var forest = Forest.FromForestMap([
            "##",
            "##",
        ]);
        var result = forest.IsTree(Point.FromYX(2, 2));

        Assert.False(result);
    }

    [Fact]
    public void IsTree_OnEmptySpot_ReturnsFalse()
    {
        var forest = Forest.FromForestMap([
            "##",
            "#.",
        ]);
        var result = forest.IsTree(Point.FromYX(1, 1));

        Assert.False(result);
    }

    [Fact]
    public void IsTree_OnTreeSpot_ReturnsTrue()
    {
        var forest = Forest.FromForestMap([
            "..",
            ".#",
        ]);
        var result = forest.IsTree(Point.FromYX(1, 1));

        Assert.True(result);
    }
}

public class PointTests
{
    [Fact]
    public void GetPointsOnSquareClockwise_WithHorizontallyAlignedPoints_ReturnsGridAlignedSquare()
    {
        var pointA = Point.FromYX(0, 0);
        var pointB = Point.FromYX(0, 1);

        Point[] expected = [pointA, pointB, Point.FromYX(1, 1), Point.FromYX(1, 0)];
        var result = Point.GetPointsOnSquareClockwise(pointA, pointB);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetPointsOnSquareClockwise_WithVerticallyAlignedPoints_ReturnsGridAlignedSquare()
    {
        var pointA = Point.FromYX(0, 0);
        var pointB = Point.FromYX(1, 0);

        Point[] expected = [pointA, pointB, Point.FromYX(1, -1), Point.FromYX(0, -1)];
        var result = Point.GetPointsOnSquareClockwise(pointA, pointB);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetPointsOnSquareClockwise_WithUnalignedPoints_ReturnsUnalignedSquare()
    {
        var pointA = Point.FromYX(0, 0);
        var pointB = Point.FromYX(1, 1);

        Point[] expected = [pointA, pointB, Point.FromYX(2, 0), Point.FromYX(1, -1)];
        var result = Point.GetPointsOnSquareClockwise(pointA, pointB);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetPointsOnSquareClockwise_WithDuplicatePoints_ReturnsPointFourTimes()
    {
        var point = Point.FromYX(0, 0);
        Point[] expected = [point, point, point, point];
        var result = Point.GetPointsOnSquareClockwise(point, point);

        Assert.Equal(expected, result);
    }
}

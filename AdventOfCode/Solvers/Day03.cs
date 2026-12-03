namespace AdventOfCode;

public class Day03 : ISolver
{
    public object Part1(string[] input)
    {
        Forest forest = Forest.FromForestMap(input);
        GridAlignedProtocol protocol = new(forest);
        return protocol.CountSquares();
    }

    public object Part2(string[] input)
    {
        Forest forest = Forest.FromForestMap(input);
        UnalignedProtocol protocol = new(forest);
        return protocol.CountSquares();
    }
}

class Forest
{
    const char TreeIcon = '#';
    const char GroundIcon = '.';

    readonly string[] _forestMap;

    private Forest(string[] forestMap)
    {
        _forestMap = [.. forestMap];
    }

    public static Forest FromForestMap(string[] forestMap)
    {
        ValidateForestMap(forestMap);
        return new Forest(forestMap);
    }

    static void ValidateForestMap(string[] forestMap)
    {
        if (!forestMap.IsBalanced())
        {
            throw new ArgumentException("Invalid forest map: map is unbalanced.", nameof(forestMap));
        }
        if (!forestMap.All(row => row.All(cell => cell is GroundIcon or TreeIcon)))
        {
            throw new ArgumentException("Invalid forest map: map contains invalid characters.", nameof(forestMap));
        }
    }

    public int Height => _forestMap.Length;
    public int Width => _forestMap.Length is 0 ? 0 : _forestMap[0].Length;

    public IEnumerable<Point> AllTrees() =>
        Enumerable
            .Range(0, Height)
            .SelectMany(row => Enumerable
                .Range(0, Width)
                .Select(col => Point.FromYX(row, col))
                .Where(IsTree)
            );

    public IEnumerable<Point> TreesRightAndNotAboveOf(Point p) =>
        Enumerable
            .Range(p.Y, Height - p.Y)
            .SelectMany(row => TreesInRowRightOf(Point.FromYX(row, p.X)));

    public IEnumerable<Point> TreesInRowRightOf(Point p) =>
        Enumerable
            .Range(p.X + 1, Width - p.X - 1)
            .Select(col => Point.FromYX(p.Y, col))
            .Where(IsTree);

    public bool IsTree(Point p) =>
        ContainsPoint(p) &&
        _forestMap[p.Y][p.X] is TreeIcon;

    bool ContainsPoint(Point p) =>
        p.Y >= 0 &&
        p.Y < Height &&
        p.X >= 0 &&
        p.X < Width;
}

abstract class AfforestationProtocol(Forest forest)
{
    protected Forest Forest { get; } = forest;

    public int CountSquares() =>
        Forest
            .AllTrees()
            .Sum(CountSquaresWithTopCornerAt);

    int CountSquaresWithTopCornerAt(Point topCorner) =>
        NextClockwiseCornerCandidates(topCorner)
            .Count(nextCorner => ArePointsPartOfSquare(topCorner, nextCorner));

    protected abstract IEnumerable<Point> NextClockwiseCornerCandidates(Point topCorner);

    bool ArePointsPartOfSquare(Point topCorner, Point nextCorner) =>
        Point
            .GetPointsOnSquareClockwise(topCorner, nextCorner)
            .All(Forest.IsTree);
}

class GridAlignedProtocol(Forest forest) : AfforestationProtocol(forest)
{
    protected override IEnumerable<Point> NextClockwiseCornerCandidates(Point topCorner) =>
        Forest.TreesInRowRightOf(topCorner);
}

class UnalignedProtocol(Forest forest) : AfforestationProtocol(forest)
{
    protected override IEnumerable<Point> NextClockwiseCornerCandidates(Point topCorner) =>
        Forest.TreesRightAndNotAboveOf(topCorner);
}

record Point
{
    private Point(int y, int x)
    {
        Y = y;
        X = x;
    }

    public int Y { get; }
    public int X { get; }

    public static Point FromYX(int y, int x) => new(y, x);

    public static IReadOnlyList<Point> GetPointsOnSquareClockwise(Point pointA, Point pointB)
    {
        int dx = pointB.X - pointA.X;
        int dy = pointB.Y - pointA.Y;

        return [
            pointA,
            pointB,
            FromYX(pointB.Y + dx, pointB.X - dy),
            FromYX(pointA.Y + dx, pointA.X - dy),
        ];
    }
}

file static class StringArrayExtensions
{
    extension(string[] xs)
    {
        public bool IsBalanced() => xs.All(x => x.Length == xs[0].Length);
    }
}

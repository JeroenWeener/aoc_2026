namespace AdventOfCode.Tests;

public class Day02Tests
{
    readonly Day02 _solver = new();

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1_ReturnsTotalDistanceMoved(string program, int expectedDistance)
    {
        var result = _solver.Part1([program]);

        Assert.Equal(expectedDistance, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2_ReturnsTotalDistanceMovedAfterOptimizing(string program, int expectedDistance)
    {
        var result = _solver.Part2([program]);

        Assert.Equal(expectedDistance, result);
    }
}

public class WaypointsTests
{
    [Theory]
    [InlineData('r', 'o')]
    [InlineData('o', 'y')]
    [InlineData('y', 'g')]
    [InlineData('g', 'b')]
    [InlineData('b', 'v')]
    [InlineData('v', 'r')]
    public void GetDistance_ToNextWaypoint_ReturnsOne(char from, char to)
    {
        var result = Waypoints.GetDistance(from, to);

        Assert.Equal(1, result);
    }

    [Theory]
    [InlineData('r')]
    [InlineData('o')]
    [InlineData('y')]
    [InlineData('g')]
    [InlineData('b')]
    [InlineData('v')]
    public void GetDistance_ToSameWaypoint_ReturnsSix(char waypoint)
    {
        var result = Waypoints.GetDistance(waypoint, waypoint);

        Assert.Equal(6, result);
    }

    [Theory]
    [InlineData('r', 6)]
    [InlineData('o', 1)]
    [InlineData('y', 2)]
    [InlineData('g', 3)]
    [InlineData('b', 4)]
    [InlineData('v', 5)]
    public void GetDistance_FromRedToWaypoint_ReturnsDistance(char to, int expectedDistance)
    {
        var result = Waypoints.GetDistance('r', to);

        Assert.Equal(expectedDistance, result);
    }
}

public class ProgramOptimizerTests
{
    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    [InlineData("vbgyor", "rvbgyo")]
    public void Optimize_OrdersWaypoints_ToMaximizeDistance(string program, string expectedOptimizedProgram)
    {
        var result = ProgramOptimizer.Optimize(program, 'r');

        Assert.Equal(expectedOptimizedProgram, result);
    }

    [Theory]
    [InlineData('r', "rvbgyo")]
    [InlineData('o', "orvbgy")]
    [InlineData('y', "yorvbg")]
    [InlineData('g', "gyorvb")]
    [InlineData('b', "bgyorv")]
    [InlineData('v', "vbgyor")]
    public void OptimalWaypointOrderFrom_ReturnsReversedOrderRotatedToStart(char startPosition, string expectedOrder)
    {
        var result = ProgramOptimizer.GetOptimalWaypointOrderFrom(startPosition);

        Assert.Equal(expectedOrder, result);
    }
}

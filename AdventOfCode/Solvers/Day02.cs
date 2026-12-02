namespace AdventOfCode;

public class Day02 : ISolver
{
    public object Part1(string[] input)
    {
        char startPosition = 'r';
        string program = input.First();
        return CalculateDistanceMoved(program, startPosition);
    }

    public object Part2(string[] input)
    {
        char startPosition = 'r';
        string program = input.First();
        string optimizedProgram = ProgramOptimizer.Optimize(program, startPosition);
        return CalculateDistanceMoved(optimizedProgram, startPosition);
    }

    static int CalculateDistanceMoved(string program, char startPosition)
    {
        Robot robot = new(startPosition);
        robot.ExecuteProgram(program);
        return robot.DistanceMoved;
    }
}

class Robot(char startPosition)
{
    char _position = startPosition;
    public int DistanceMoved { get; private set; } = 0;

    public void ExecuteProgram(string program)
    {
        foreach (char waypoint in program)
        {
            MoveTo(waypoint);
        }
    }

    void MoveTo(char to)
    {
        DistanceMoved += Waypoints.GetDistance(_position, to);
        _position = to;
    }
}

static class Waypoints
{
    public const string Order = "roygbv";

    public static int GetDistance(char from, char to)
    {
        int fromIndex = Order.IndexOf(from);
        int toIndex = Order.IndexOf(to);
        int distance = toIndex - fromIndex;
        return distance <= 0 ? distance + Order.Length : distance;
    }
}

static class ProgramOptimizer
{
    public static string Optimize(string program, char startPosition)
    {
        string optimalWaypointOrder = GetOptimalWaypointOrderFrom(startPosition);
        return string.Concat(program.OrderBy(optimalWaypointOrder.IndexOf));
    }

    internal static string GetOptimalWaypointOrderFrom(char startPosition)
    {
        string reversedOrder = string.Concat(Waypoints.Order.Reverse());
        int start = reversedOrder.IndexOf(startPosition);
        return reversedOrder[start..] + reversedOrder[..start];
    }
}

namespace AdventOfCode;

using System.Reflection;

static class SolverFactory
{
    public static ISolver Create(string dayNumber)
    {
        string className = $"{typeof(ISolver).Namespace}.Day{dayNumber}";
        Type? type = Assembly.GetExecutingAssembly().GetType(className);

        if (type is null || !type.IsAssignableTo(typeof(ISolver)))
        {
            throw new ArgumentException($"No solver found named {className}.");
        }

        return (ISolver)Activator.CreateInstance(type)!;
    }
}

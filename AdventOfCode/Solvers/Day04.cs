namespace AdventOfCode;

public class Day04 : ISolver
{
    public object Part1(string[] input)
    {
        IEnumerable<Barcode> barcodes = input.Select(colorStrip => new Barcode(colorStrip));
        IEnumerable<string> instructionsPerBarcode = barcodes.Select(barcode => barcode.CreateMinimumInstructions());
        return instructionsPerBarcode.Sum(instructions => instructions.Length);
    }

    public object Part2(string[] input)
    {
        Barcode barcode = new(string.Concat(input));
        string instructions = barcode.CreateMinimumInstructions();
        return instructions.Length;
    }
}

class Barcode(string colorStrip)
{
    const char UnreadableColor = '?';

    readonly string _colorStrip = colorStrip;

    public string CreateMinimumInstructions() =>
        Enumerable
            .Range(1, _colorStrip.Length)
            .Select(SegmentAndPadLast)
            .Select(Squash)
            .OfType<string>()
            .FirstOrDefault("");

    string[] SegmentAndPadLast(int segmentLength) =>
        _colorStrip
            .Chunk(segmentLength)
            .Select(segmentChars => new string(segmentChars))
            .Select(segment => segment.PadRight(segmentLength, UnreadableColor))
            .ToArray();

    internal static string? Squash(IReadOnlyCollection<string> segments)
    {
        int segmentLength = segments.FirstOrDefault("").Length;
        char[] instructions = new char[segmentLength];
        for (int position = 0; position < segmentLength; position++)
        {
            IEnumerable<char> colorsAtPosition = segments.Select(segment => segment[position]);
            if (SquashAtPosition(colorsAtPosition) is not char color)
            {
                return null;
            }
            instructions[position] = color;
        }
        return new string(instructions);
    }

    static char? SquashAtPosition(IEnumerable<char> colors)
    {
        char[] distinctColors = DistinctColors(colors);
        if (distinctColors.Length > 1)
        {
            return null;
        }
        return distinctColors.FirstOrDefault(UnreadableColor);
    }

    static char[] DistinctColors(IEnumerable<char> colors) =>
        colors
            .Where(color => color is not UnreadableColor)
            .Distinct()
            .ToArray();
}

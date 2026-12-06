namespace AdventOfCode2026.Days;

internal abstract class Day
{
    protected Day()
    {
        _lazyLines = new(() => ReadLines());
    }

    public bool Real { get; init; } = false;

    public bool Skip { get; init; } = false;


    private readonly Lazy<string[]> _lazyLines;
    public string[] Lines => _lazyLines.Value;

    public abstract int DayDate { get; }

    public abstract string ExecuteFirst();

    public abstract string ExecuteSecond();

    protected string[] ReadLines(int? subDay = null)
    {
        var inputDir = Real ? "RealInput" : "TestInput";
        var filePath = subDay.HasValue ? $"{inputDir}\\{DayDate}.{subDay}.txt" : $"{inputDir}\\{DayDate}.txt";
        return File.ReadAllLines(filePath);
    }

    public char[][] GetCharMatrix()
        => Lines.Select(l => l.ToCharArray()).ToArray();
}
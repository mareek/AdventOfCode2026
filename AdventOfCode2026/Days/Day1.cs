namespace AdventOfCode2026.Days;

internal class Day1(bool real) : Day(real)
{
    public override int DayDate => 1;

    public override string ExecuteFirst()
    {
        return Lines.Select(long.Parse)
                    .GroupBy(v => v)
                    .Select(g => new { id = g.Key, count = g.Count() })
                    .OrderByDescending(v => v.count)
                    .Select(v => v.id)
                    .Take(3)
                    .Aggregate((a, b) => a * b)
                    .ToString();
    }

    public override string ExecuteSecond()
    {
        return Lines.Select(long.Parse)
                    .GroupBy(v => v)
                    .Select(g => new { id = g.Key, count = g.Count() })
                    .OrderBy(v => v.count)
                    .Select(v => v.id)
                    .Take(3)
                    .Aggregate((a, b) => a * b)
                    .ToString();
    }
}

using System.Diagnostics;
using AdventOfCode2026.Days;

Day[] days =
    [
    new Day1(),
    new Day2(),
    new Day3(),
    new Day4 { Real = false },
    new Day5(),
    new Day6 { Skip = true },
    ];

foreach (var day in days)
{
    if (day.Skip)
        Console.WriteLine($"Day {day.DayDate:00} Skipped");
    else
    {
        //Warmup
        _ = day.Lines;

        var chrono = Stopwatch.StartNew();
        var firstResponse = day.ExecuteFirst();
        chrono.Stop();
        var firstDuration = chrono.ElapsedMilliseconds;

        chrono = Stopwatch.StartNew();
        var secondResponse = day.ExecuteSecond();
        chrono.Stop();
        var secondDuration = chrono.ElapsedMilliseconds;

        Console.WriteLine($"Day {day.DayDate:00} : {firstResponse} ({firstDuration:#0} ms) | {secondResponse} ({secondDuration:#0} ms)");
    }
}

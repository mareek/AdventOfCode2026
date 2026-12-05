using System.Diagnostics;
using AdventOfCode2026.Days;

const bool Real = false;

Day[] days =
    [
    new Day1 { Real = Real },
    new Day2 { Real = Real },
    new Day3 { Real = Real, Slow = true },
    new Day4 { Real = Real, Slow = true },
    ];

foreach (var day in days)
{
    if (Real && day.Slow)
        Console.WriteLine($"Day {day.DayDate:00} : Too slow");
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

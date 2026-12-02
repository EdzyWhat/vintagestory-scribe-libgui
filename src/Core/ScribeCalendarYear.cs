namespace Scribe.Core;

/// <summary>One day cell of the year view: its day number, whether any dated block lands on it, and whether
/// it is today.</summary>
public sealed record ScribeCalendarYearDay(int Day, bool HasTask, bool IsToday);

/// <summary>One month of the year view: its number (1 to 12) and one cell per day of the month.</summary>
public sealed record ScribeCalendarMonthGrid(int Month, IReadOnlyList<ScribeCalendarYearDay> Days);

/// <summary>
/// The year view's layout model: twelve small month grids that mark the days holding a dated block. A block
/// marks the day of its clamped date, so a stored day past the month's end marks the last day, and the
/// same <see cref="ScribeDateRules.ShowsDate"/> rule as <see cref="ScribeCalendarMonth"/> decides which
/// blocks count (done tasks do; undated rows and notes do not; a repeating task counts only on its stored
/// date). Pure; the Mod layer only draws it.
/// </summary>
public static class ScribeCalendarYear
{
    /// <summary>Builds the twelve months of <paramref name="year"/>, clamped to the accepted range.</summary>
    public static IReadOnlyList<ScribeCalendarMonthGrid> Build(int year, IReadOnlyList<ScribeBlock> blocks,
        ScribeDate today, IScribeCalendarShape shape)
    {
        year = Math.Clamp(year, 1, ScribeDate.MaxYear);

        var marked = new HashSet<(int Month, int Day)>();
        foreach (var block in blocks)
        {
            if (!ScribeDateRules.ShowsDate(block)) continue;
            var date = shape.Clamp(block.Date!.Value);
            if (date.Year == year) marked.Add((date.Month, date.Day));
        }

        var clampedToday = shape.Clamp(today);
        var months = new ScribeCalendarMonthGrid[ScribeDate.MonthsPerYear];
        for (int month = 1; month <= ScribeDate.MonthsPerYear; month++)
        {
            int dayCount = shape.DaysInMonth(year, month);
            bool todaysMonth = clampedToday.Year == year && clampedToday.Month == month;
            var days = new ScribeCalendarYearDay[dayCount];
            for (int d = 1; d <= dayCount; d++)
            {
                days[d - 1] = new ScribeCalendarYearDay(d, marked.Contains((month, d)), todaysMonth && clampedToday.Day == d);
            }
            months[month - 1] = new ScribeCalendarMonthGrid(month, days);
        }
        return months;
    }
}

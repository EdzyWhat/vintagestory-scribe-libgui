namespace Scribe.Core;

/// <summary>One day box of the month view: its day number, whether it is today, and the indices (into the
/// document's blocks, in document order) of the dated blocks that fall on it.</summary>
public sealed record ScribeCalendarDay(int Day, bool IsToday, IReadOnlyList<int> BlockIndices);

/// <summary>
/// The month view's layout model: the day boxes of one viewed month and how to move between months.
/// A block lands on the day of its clamped date, so a stored day past the month's end shows on the last
/// day. Pure; the Mod layer only draws it.
/// </summary>
public sealed class ScribeCalendarMonth
{
    public int Year { get; }
    public int Month { get; }
    public IReadOnlyList<ScribeCalendarDay> Days { get; }

    /// <summary>Whether this is today's month, so the Today button is hidden.</summary>
    public bool IsTodaysMonth { get; }

    private ScribeCalendarMonth(int year, int month, IReadOnlyList<ScribeCalendarDay> days, bool isTodaysMonth)
    {
        Year = year;
        Month = month;
        Days = days;
        IsTodaysMonth = isTodaysMonth;
    }

    /// <summary>Builds the viewed month. An out-of-range <paramref name="year"/> or <paramref name="month"/>
    /// is clamped to the accepted range.</summary>
    public static ScribeCalendarMonth Build(int year, int month, IReadOnlyList<ScribeBlock> blocks, ScribeDate today,
        IScribeCalendarShape shape)
    {
        year = Math.Clamp(year, 1, ScribeDate.MaxYear);
        month = Math.Clamp(month, 1, ScribeDate.MonthsPerYear);

        int dayCount = shape.DaysInMonth(year, month);
        var buckets = new List<int>[dayCount];
        for (int i = 0; i < blocks.Count; i++)
        {
            if (!ScribeDateRules.ShowsDate(blocks[i])) continue;
            var date = shape.Clamp(blocks[i].Date!.Value);
            if (date.Year != year || date.Month != month) continue;
            (buckets[date.Day - 1] ??= new List<int>()).Add(i);
        }

        var clampedToday = shape.Clamp(today);
        bool isTodaysMonth = clampedToday.Year == year && clampedToday.Month == month;
        var days = new ScribeCalendarDay[dayCount];
        for (int d = 0; d < dayCount; d++)
        {
            days[d] = new ScribeCalendarDay(d + 1, isTodaysMonth && clampedToday.Day == d + 1,
                (IReadOnlyList<int>?)buckets[d] ?? Array.Empty<int>());
        }
        return new ScribeCalendarMonth(year, month, days, isTodaysMonth);
    }

    /// <summary>The month before (<c>Year</c>, <c>Month</c>), crossing into the previous year; Month 1 of Year 1
    /// has no previous month and stays where it is.</summary>
    public static (int Year, int Month) Previous(int year, int month) =>
        month > 1 ? (year, month - 1)
        : year > 1 ? (year - 1, ScribeDate.MonthsPerYear)
        : (year, month);

    /// <summary>The month after, crossing into the next year; the last month of the maximum year stays where it is.</summary>
    public static (int Year, int Month) Next(int year, int month) =>
        month < ScribeDate.MonthsPerYear ? (year, month + 1)
        : year < ScribeDate.MaxYear ? (year + 1, 1)
        : (year, month);

    /// <summary>The columns of a month grid with <paramref name="dayCount"/> days: the fewest rows that fit
    /// <paramref name="maxColumns"/> per row, with the days spread evenly across them (9 days with at most 6
    /// columns is 2 rows of 5).</summary>
    public static int ColumnsFor(int dayCount, int maxColumns = 6)
    {
        dayCount = Math.Max(1, dayCount);
        maxColumns = Math.Max(1, maxColumns);
        int rows = (dayCount + maxColumns - 1) / maxColumns;
        return (dayCount + rows - 1) / rows;
    }

    /// <summary>How many task lines a day box with room for <paramref name="maxLines"/> lines shows, and how many
    /// tasks are left for a "+N more" line (which takes the last line). Every task shows when they all fit.</summary>
    public static (int Shown, int Hidden) Fit(int taskCount, int maxLines)
    {
        taskCount = Math.Max(0, taskCount);
        maxLines = Math.Max(1, maxLines);
        if (taskCount <= maxLines) return (taskCount, 0);
        int shown = maxLines - 1;
        return (shown, taskCount - shown);
    }
}

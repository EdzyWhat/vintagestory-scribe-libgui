namespace Scribe.Core;

/// <summary>Which view fills the Calendar's right-hand side.</summary>
public enum ScribeCalendarMode
{
    Month,
    Year,
}

/// <summary>
/// What the Calendar dialog is showing: the month or the year view, the viewed month and year (each null to
/// follow today), and the day the list is filtered to. Every change returns a new value, so the transitions
/// between the views are plain functions the dialog only calls.
/// </summary>
public sealed record ScribeCalendarView
{
    /// <summary>The view a Calendar opens in: today's month, nothing selected.</summary>
    public static readonly ScribeCalendarView Initial = new();

    public ScribeCalendarMode Mode { get; init; } = ScribeCalendarMode.Month;

    /// <summary>The month the month view shows, or null for today's month.</summary>
    public (int Year, int Month)? ViewedMonth { get; init; }

    /// <summary>The year the year view shows, or null for today's year.</summary>
    public int? ViewedYear { get; init; }

    /// <summary>The day the list is filtered to, if any.</summary>
    public (int Year, int Month, int Day)? SelectedDay { get; init; }

    public bool IsYearView => Mode == ScribeCalendarMode.Year;

    /// <summary>The year the year view shows.</summary>
    public int YearShown(ScribeDate today) => Math.Clamp(ViewedYear ?? today.Year, 1, ScribeDate.MaxYear);

    /// <summary>Opens the year view on the year of the viewed month (today's month when none is viewed).</summary>
    public ScribeCalendarView EnterYear(ScribeDate today) =>
        this with { Mode = ScribeCalendarMode.Year, ViewedYear = ViewedMonth?.Year ?? today.Year };

    /// <summary>Returns to the month view on the month that was being viewed.</summary>
    public ScribeCalendarView ReturnToMonth() => this with { Mode = ScribeCalendarMode.Month };

    /// <summary>Opens the month view on the day's month with the day selected. It selects even when the day
    /// already is.</summary>
    public ScribeCalendarView PickDay(int year, int month, int day) =>
        this with { Mode = ScribeCalendarMode.Month, ViewedMonth = (year, month), SelectedDay = (year, month, day) };

    /// <summary>Opens the month view on that month with no day selected.</summary>
    public ScribeCalendarView PickMonth(int year, int month) =>
        this with { Mode = ScribeCalendarMode.Month, ViewedMonth = (year, month), SelectedDay = null };

    /// <summary>The year before the one shown; Year 1 stays where it is.</summary>
    public ScribeCalendarView PreviousYear(ScribeDate today) =>
        this with { ViewedYear = Math.Max(1, YearShown(today) - 1) };

    /// <summary>The year after the one shown; the maximum year stays where it is.</summary>
    public ScribeCalendarView NextYear(ScribeDate today) =>
        this with { ViewedYear = Math.Min(ScribeDate.MaxYear, YearShown(today) + 1) };

    /// <summary>Shows today in the current view: today's month in the month view, today's year in the year view.</summary>
    public ScribeCalendarView ShowToday() =>
        IsYearView ? this with { ViewedYear = null } : this with { ViewedMonth = null };

    public ScribeCalendarView WithSelectedDay(int year, int month, int day) =>
        this with { SelectedDay = (year, month, day) };

    public ScribeCalendarView ClearSelectedDay() => this with { SelectedDay = null };
}

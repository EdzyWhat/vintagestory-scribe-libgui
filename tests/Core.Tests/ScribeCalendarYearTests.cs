using Scribe.Core;

namespace Scribe.Core.Tests;

// Tests for the year view's Core: the twelve-month model and the view-state transitions.
public class ScribeCalendarYearTests
{
    private static ScribeDate D(int year, int month, int day) => ScribeDate.Create(year, month, day);

    private static ScribeBlock Task(ScribeDate? date, bool done = false, bool repeat = false) =>
        new(ScribeBlockKind.Task, "Task", done: done, date: date, repeat: repeat ? ScribeRepeat.Yearly : null);

    private static readonly UniformCalendarShape Shape = new(8);
    private static readonly ScribeDate Today = D(3, 5, 4);

    private static IReadOnlyList<(int Month, int Day)> Marked(IReadOnlyList<ScribeCalendarMonthGrid> year) =>
        year.SelectMany(m => m.Days.Where(d => d.HasTask).Select(d => (m.Month, d.Day))).ToList();

    // ---- the year model ----

    [Fact]
    public void Build_HasTwelveMonthsOfOneCellPerWorldDay()
    {
        var year = ScribeCalendarYear.Build(3, Array.Empty<ScribeBlock>(), Today, new UniformCalendarShape(30));
        Assert.Equal(Enumerable.Range(1, 12), year.Select(m => m.Month));
        Assert.All(year, m => Assert.Equal(30, m.Days.Count));
        Assert.Equal(1, year[0].Days[0].Day);
        Assert.Equal(30, year[11].Days[^1].Day);
    }

    [Fact]
    public void Build_MarksDaysHoldingTasks_RegardlessOfCount()
    {
        var blocks = new[] { Task(D(3, 5, 2)), Task(D(3, 7, 6)), Task(D(3, 7, 6)), Task(D(3, 7, 6)) };
        var year = ScribeCalendarYear.Build(3, blocks, Today, Shape);
        Assert.Equal(new[] { (5, 2), (7, 6) }, Marked(year));
    }

    [Fact]
    public void Build_ADayWithOnlyADoneTaskIsMarked()
    {
        var year = ScribeCalendarYear.Build(3, new[] { Task(D(3, 2, 3), done: true) }, Today, Shape);
        Assert.Equal(new[] { (2, 3) }, Marked(year));
    }

    [Fact]
    public void Build_IgnoresUndatedRowsAndNotes()
    {
        var blocks = new[] { Task(null), new ScribeBlock(ScribeBlockKind.Text, "Note", date: D(3, 5, 3)) };
        Assert.Empty(Marked(ScribeCalendarYear.Build(3, blocks, Today, Shape)));
    }

    [Fact]
    public void Build_AClampedDayMarksTheMonthsLastDay()
    {
        var year = ScribeCalendarYear.Build(3, new[] { Task(D(3, 5, 30)) }, Today, Shape);
        Assert.Equal(new[] { (5, 8) }, Marked(year));
    }

    [Fact]
    public void Build_OnlyTheViewedYearIsMarked()
    {
        var blocks = new[] { Task(D(2, 5, 2)), Task(D(4, 5, 2)) };
        Assert.Empty(Marked(ScribeCalendarYear.Build(3, blocks, Today, Shape)));
    }

    [Fact]
    public void Build_ARepeatingTaskMarksOnlyItsStoredDate()
    {
        var blocks = new[] { Task(D(2, 6, 3), repeat: true) };
        Assert.Equal(new[] { (6, 3) }, Marked(ScribeCalendarYear.Build(2, blocks, Today, Shape)));
        Assert.Empty(Marked(ScribeCalendarYear.Build(3, blocks, Today, Shape)));
    }

    [Fact]
    public void Build_MarksTodayOnlyInTodaysYear()
    {
        var year = ScribeCalendarYear.Build(3, Array.Empty<ScribeBlock>(), Today, Shape);
        var todays = year.SelectMany(m => m.Days.Where(d => d.IsToday).Select(d => (m.Month, d.Day))).ToList();
        Assert.Equal(new[] { (5, 4) }, todays);
        Assert.DoesNotContain(ScribeCalendarYear.Build(4, Array.Empty<ScribeBlock>(), Today, Shape).SelectMany(m => m.Days), d => d.IsToday);
    }

    [Fact]
    public void Build_TodayClampsInAShorterMonth()
    {
        var year = ScribeCalendarYear.Build(3, Array.Empty<ScribeBlock>(), D(3, 5, 30), Shape);
        Assert.True(year[4].Days[^1].IsToday);
    }

    [Fact]
    public void Build_ClampsAnOutOfRangeYear()
    {
        Assert.Equal(12, ScribeCalendarYear.Build(0, Array.Empty<ScribeBlock>(), Today, Shape).Count);
        Assert.Equal(12, ScribeCalendarYear.Build(ScribeDate.MaxYear + 40, Array.Empty<ScribeBlock>(), Today, Shape).Count);
    }

    [Fact]
    public void Build_AgreesWithTheUnionOfTheTwelveMonthModels()
    {
        var blocks = new[]
        {
            Task(D(3, 1, 1)), Task(D(3, 5, 30)), Task(D(3, 12, 8), done: true), Task(D(3, 7, 2), repeat: true),
            Task(D(2, 5, 2)), Task(null), new ScribeBlock(ScribeBlockKind.Text, "n", date: D(3, 5, 3)),
            Task(D(3, 5, 8), done: false),
        };
        var fromYear = Marked(ScribeCalendarYear.Build(3, blocks, Today, Shape));
        var fromMonths = Enumerable.Range(1, 12)
            .SelectMany(m => ScribeCalendarMonth.Build(3, m, blocks, Today, Shape).Days
                .Where(d => d.BlockIndices.Count > 0).Select(d => (m, d.Day)))
            .ToList();
        Assert.Equal(fromMonths, fromYear);
    }

    // ---- the view state ----

    [Fact]
    public void View_StartsOnTodaysMonthWithNothingSelected()
    {
        var view = ScribeCalendarView.Initial;
        Assert.False(view.IsYearView);
        Assert.Null(view.ViewedMonth);
        Assert.Null(view.SelectedDay);
    }

    [Fact]
    public void EnterYear_UsesTheViewedMonthsYear_ElseTodays_AndKeepsTheSelectedDay()
    {
        var picked = ScribeCalendarView.Initial.PickDay(7, 2, 3);
        Assert.Equal(7, picked.EnterYear(Today).YearShown(Today));
        Assert.Equal((7, 2, 3), picked.EnterYear(Today).SelectedDay);
        Assert.True(picked.EnterYear(Today).IsYearView);
        Assert.Equal(3, ScribeCalendarView.Initial.EnterYear(Today).YearShown(Today));
    }

    [Fact]
    public void ReturnToMonth_ShowsTheMonthThatWasViewed_EvenAfterMovingYears()
    {
        var view = ScribeCalendarView.Initial.PickMonth(7, 2).EnterYear(Today).NextYear(Today).NextYear(Today).ReturnToMonth();
        Assert.False(view.IsYearView);
        Assert.Equal((7, 2), view.ViewedMonth);
    }

    [Fact]
    public void PickDay_OpensThatMonthAndSelectsTheDay_EvenWhenItIsAlreadySelected()
    {
        var year = ScribeCalendarView.Initial.PickDay(3, 4, 9).EnterYear(Today);
        var picked = year.PickDay(3, 4, 9);
        Assert.False(picked.IsYearView);
        Assert.Equal((3, 4), picked.ViewedMonth);
        Assert.Equal((3, 4, 9), picked.SelectedDay);

        Assert.Equal((3, 6, 2), year.PickDay(3, 6, 2).SelectedDay);
    }

    [Fact]
    public void PickMonth_OpensThatMonthAndClearsTheSelectedDay()
    {
        var view = ScribeCalendarView.Initial.PickDay(3, 4, 9).EnterYear(Today).PickMonth(3, 8);
        Assert.False(view.IsYearView);
        Assert.Equal((3, 8), view.ViewedMonth);
        Assert.Null(view.SelectedDay);
    }

    [Fact]
    public void YearNavigation_MovesByOneAndStopsAtBothEnds()
    {
        var view = ScribeCalendarView.Initial.EnterYear(Today);
        Assert.Equal(4, view.NextYear(Today).YearShown(Today));
        Assert.Equal(2, view.PreviousYear(Today).YearShown(Today));

        var first = ScribeCalendarView.Initial.PickMonth(1, 1).EnterYear(Today);
        Assert.Equal(1, first.PreviousYear(Today).YearShown(Today));

        var last = ScribeCalendarView.Initial.PickMonth(ScribeDate.MaxYear, 12).EnterYear(Today);
        Assert.Equal(ScribeDate.MaxYear, last.NextYear(Today).YearShown(Today));
    }

    [Fact]
    public void ShowToday_FollowsTodayInWhicheverViewIsShowing()
    {
        var month = ScribeCalendarView.Initial.PickMonth(7, 2).ShowToday();
        Assert.Null(month.ViewedMonth);

        var year = ScribeCalendarView.Initial.PickMonth(7, 2).EnterYear(Today).NextYear(Today).ShowToday();
        Assert.True(year.IsYearView);
        Assert.Equal(3, year.YearShown(Today));
        Assert.Equal((7, 2), year.ViewedMonth);
    }

    [Fact]
    public void YearShown_ClampsATodayPastTheCap()
    {
        Assert.Equal(ScribeDate.MaxYear, ScribeCalendarView.Initial.YearShown(D(ScribeDate.MaxYear, 1, 1)));
    }
}

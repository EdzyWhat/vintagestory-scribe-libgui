using Scribe.Core;

namespace Scribe.Core.Tests;

public class ScribeReminderTests
{
    private static readonly UniformCalendarShape Shape = new(10);
    private static ScribeDate D(int y, int m, int d) => ScribeDate.Create(y, m, d);
    private static ScribeReminderInput Task(ScribeDate? date, bool done = false, bool completable = true, bool orphaned = false) =>
        new(date, done, completable, orphaned);
    private static ScribePlayerSettings S(ScribeReminderTime t = ScribeReminderTime.Dawn, int ahead = 0) =>
        new() { ReminderTime = t, RemindDaysAhead = ahead };

    // ---- ReminderHour ----

    [Theory]
    [InlineData(ScribeReminderTime.Midnight, 24, 0)]
    [InlineData(ScribeReminderTime.Dawn, 24, 6)]
    [InlineData(ScribeReminderTime.Noon, 24, 12)]
    [InlineData(ScribeReminderTime.Dusk, 24, 18)]
    [InlineData(ScribeReminderTime.Dawn, 20, 5)]
    [InlineData(ScribeReminderTime.Noon, 20, 10)]
    [InlineData(ScribeReminderTime.Dusk, 20, 15)]
    [InlineData(ScribeReminderTime.Midnight, 20, 0)]
    public void ReminderHour_IsAFractionOfTheDay(ScribeReminderTime t, double hours, double expected) =>
        Assert.Equal(expected, ScribeDateRules.ReminderHour(t, hours));

    // ---- IsReminding ----

    [Theory]
    [InlineData(ScribeReminderTime.Dawn, 5.9, false)]
    [InlineData(ScribeReminderTime.Dawn, 6.0, true)]
    [InlineData(ScribeReminderTime.Noon, 11.9, false)]
    [InlineData(ScribeReminderTime.Noon, 12.0, true)]
    [InlineData(ScribeReminderTime.Dusk, 17.9, false)]
    [InlineData(ScribeReminderTime.Dusk, 18.0, true)]
    [InlineData(ScribeReminderTime.Midnight, 0.0, true)]
    public void IsReminding_OnTheReminderDay_FollowsTheReminderTime(ScribeReminderTime t, double hour, bool expected) =>
        Assert.Equal(expected, ScribeDateRules.IsReminding(Task(D(1, 1, 5)), D(1, 1, 5), hour, 24, S(t), Shape));

    [Fact]
    public void IsReminding_DaysAhead_StartsEarlier()
    {
        var input = Task(D(1, 1, 8));
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 4), 23, 24, S(ahead: 3), Shape));
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 5), 5, 24, S(ahead: 3), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 1, 5), 6, 24, S(ahead: 3), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 1, 9), 0, 24, S(ahead: 3), Shape));
    }

    [Fact]
    public void IsReminding_ZeroAhead_StaysRemindingWhenOverdue()
    {
        var input = Task(D(1, 1, 5));
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 4), 23, 24, S(), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 1, 5), 6, 24, S(), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 3, 1), 0, 24, S(), Shape));
    }

    [Fact]
    public void IsReminding_SevenDaysAheadCrossesMonthAndYear()
    {
        var input = Task(D(3, 1, 2));
        // 10 days a month: 7 days before Y3 M1 D2 is Y2 M12 D5.
        Assert.False(ScribeDateRules.IsReminding(input, D(2, 12, 4), 23, 24, S(ahead: 7), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(2, 12, 5), 6, 24, S(ahead: 7), Shape));
    }

    [Fact]
    public void IsReminding_MomentBeforeFirstDay_IsAlreadyPast()
    {
        Assert.True(ScribeDateRules.IsReminding(Task(D(1, 1, 3)), D(1, 1, 1), 0, 24, S(ahead: 7), Shape));
    }

    [Theory]
    [InlineData(20)]
    [InlineData(24)]
    public void IsReminding_UsesTheDayLength(double hoursPerDay)
    {
        var input = Task(D(1, 1, 5));
        double dawn = hoursPerDay / 4;
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 5), dawn - 0.1, hoursPerDay, S(), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 1, 5), dawn, hoursPerDay, S(), Shape));
    }

    [Fact]
    public void IsReminding_NeverForDoneUndatedOrphanedOrNonTask()
    {
        var today = D(1, 2, 1);
        Assert.False(ScribeDateRules.IsReminding(Task(D(1, 1, 5), done: true), today, 12, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Task(null), today, 12, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Task(D(1, 1, 5), orphaned: true), today, 12, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Task(D(1, 1, 5), completable: false), today, 12, 24, S(), Shape));
    }

    [Fact]
    public void IsReminding_ClampedDay_UsesTheMonthEnd()
    {
        // Day 200 clamps to day 10 of a 10-day month.
        var input = Task(D(1, 1, 200));
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 9), 23, 24, S(), Shape));
        Assert.True(ScribeDateRules.IsReminding(input, D(1, 1, 10), 6, 24, S(), Shape));
    }

    [Fact]
    public void IsReminding_LoweredDaysAhead_StopsReminding_AndTimeBackwardStops()
    {
        var input = Task(D(1, 1, 8));
        var today = D(1, 1, 5);
        Assert.True(ScribeDateRules.IsReminding(input, today, 6, 24, S(ahead: 3), Shape));
        Assert.False(ScribeDateRules.IsReminding(input, today, 6, 24, S(ahead: 1), Shape));
        Assert.False(ScribeDateRules.IsReminding(input, D(1, 1, 4), 6, 24, S(ahead: 3), Shape));
    }

    [Fact]
    public void ReminderInput_For_ComesFromThePinSnapshot()
    {
        var pin = new ScribePinnedRef { Kind = ScribeBlockKind.Task, Date = D(1, 1, 1), LastKnownDone = true };
        var input = ScribeReminderInput.For(pin);
        Assert.True(input.Done);
        Assert.True(input.Completable);
        Assert.True(ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Link }).Completable);
        Assert.True(ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Tracker }).Completable);
        Assert.False(ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Text }).Completable);
        Assert.True(ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Craft }).Completable);
    }

    // ---- Trackers and Links ----

    [Theory]
    [InlineData(ScribeBlockKind.Tracker)]
    [InlineData(ScribeBlockKind.Link)]
    public void IsReminding_ADatedTrackerOrLink_FollowsTheTaskRules(ScribeBlockKind kind)
    {
        var date = D(1, 1, 5);
        ScribeReminderInput Input(ScribeDate? d, bool done = false) =>
            ScribeReminderInput.For(new ScribePinnedRef { Kind = kind, Date = d, LastKnownDone = done });

        Assert.True(ScribeDateRules.IsReminding(Input(date), date, 6, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Input(date, done: true), date, 6, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Input(null), date, 6, 24, S(), Shape));
        Assert.False(ScribeDateRules.IsReminding(Input(D(1, 1, 9)), date, 6, 24, S(), Shape));
    }

    [Fact]
    public void IsReminding_ADatedNote_NeverReminds_ButADatedCraftDoes()
    {
        var date = D(1, 1, 5);
        var note = ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Text, Date = date });
        Assert.False(ScribeDateRules.IsReminding(note, date, 6, 24, S(), Shape));
        var craft = ScribeReminderInput.For(new ScribePinnedRef { Kind = ScribeBlockKind.Craft, Date = date });
        Assert.True(ScribeDateRules.IsReminding(craft, date, 6, 24, S(), Shape));
    }

    [Fact]
    public void IsReminding_ATrackerWhoseCountIsMetButNotChecked_StillReminds()
    {
        var date = D(1, 1, 5);
        var pin = new ScribePinnedRef { Kind = ScribeBlockKind.Tracker, Date = date, CurrentQuantity = 99, LastKnownDone = false };
        Assert.True(ScribeDateRules.IsReminding(ScribeReminderInput.For(pin), date, 6, 24, S(), Shape));
    }

    // ---- ShouldFireReminder ----

    [Fact]
    public void ShouldFireReminder_ComparesStoredDates()
    {
        Assert.True(ScribeDateRules.ShouldFireReminder(true, D(1, 1, 5), null));
        Assert.True(ScribeDateRules.ShouldFireReminder(true, D(1, 1, 5), D(1, 1, 4)));
        Assert.False(ScribeDateRules.ShouldFireReminder(true, D(1, 1, 5), D(1, 1, 5)));
        Assert.False(ScribeDateRules.ShouldFireReminder(false, D(1, 1, 5), null));
        // Two stored days that clamp to the same day are still different dates.
        Assert.True(ScribeDateRules.ShouldFireReminder(true, D(1, 1, 200), D(1, 1, 10)));
    }

    // ---- Planner ----

    private static readonly Guid Doc = Guid.NewGuid();
    private static readonly Guid T1 = Guid.NewGuid(), T2 = Guid.NewGuid(), T3 = Guid.NewGuid();
    private static readonly IReadOnlyDictionary<ScribeReminderKey, ScribeReminderPrevious> NoPrev =
        new Dictionary<ScribeReminderKey, ScribeReminderPrevious>();

    private static ScribeReminderPin Pin(Guid task, ScribeDate? date, bool reminding, bool done = false, ScribeDate? reminded = null) =>
        new(Doc, task, date, done, reminding, reminded);
    private static ScribeReminderKey Key(Guid task, ScribeDate date) => new(Doc, task, date);

    [Fact]
    public void Planner_FirstEvaluation_ReportsOneAwayLine()
    {
        var sent = new HashSet<ScribeReminderKey>();
        var pins = new[] { Pin(T1, D(1, 1, 1), true), Pin(T2, D(1, 1, 2), true), Pin(T3, D(1, 1, 3), true, reminded: D(1, 1, 3)) };
        var plan = ScribeReminderPlanner.Plan(pins, NoPrev, sent, true, 0, chatOn: true);
        Assert.Equal(2, plan.Record.Count);
        Assert.Equal(ScribeReminderLine.Away, plan.Line);
        Assert.Equal(2, plan.Count);
        Assert.Empty(plan.Announce);
    }

    [Fact]
    public void Planner_FirstEvaluation_OnePin_UsesAwayWithCountOne()
    {
        var plan = ScribeReminderPlanner.Plan(new[] { Pin(T1, D(1, 1, 1), true) }, NoPrev,
            new HashSet<ScribeReminderKey>(), true, 0, true);
        Assert.Equal(ScribeReminderLine.Away, plan.Line);
        Assert.Equal(1, plan.Count);
    }

    [Fact]
    public void Planner_FirstEvaluation_NoPins_OrChatOff_WritesNoLine()
    {
        var none = ScribeReminderPlanner.Plan(Array.Empty<ScribeReminderPin>(), NoPrev, new HashSet<ScribeReminderKey>(), true, 0, true);
        Assert.Empty(none.Record);
        Assert.Equal(ScribeReminderLine.None, none.Line);

        var off = ScribeReminderPlanner.Plan(new[] { Pin(T1, D(1, 1, 1), true) }, NoPrev, new HashSet<ScribeReminderKey>(), true, 0, false);
        Assert.Single(off.Record);
        Assert.Equal(ScribeReminderLine.None, off.Line);
    }

    [Fact]
    public void Planner_NewlyPinnedAlreadyReminding_RecordsSilently()
    {
        var plan = ScribeReminderPlanner.Plan(new[] { Pin(T1, D(1, 1, 1), true) }, NoPrev,
            new HashSet<ScribeReminderKey>(), false, 0, true);
        Assert.Single(plan.Record);
        Assert.Empty(plan.Announce);
        Assert.Equal(ScribeReminderLine.None, plan.Line);
    }

    [Fact]
    public void Planner_DateMovedToThePast_RecordsSilently()
    {
        var prev = new Dictionary<ScribeReminderKey, ScribeReminderPrevious>
        {
            [Key(T1, D(1, 1, 9))] = new(false, false, 0),
        };
        var plan = ScribeReminderPlanner.Plan(new[] { Pin(T1, D(1, 1, 1), true) }, prev, new HashSet<ScribeReminderKey>(), false, 0, true);
        Assert.Single(plan.Record);
        Assert.Equal(ScribeReminderLine.None, plan.Line);
    }

    [Fact]
    public void Planner_UncheckedOverdueTask_RecordsSilently()
    {
        var date = D(1, 1, 1);
        var prev = new Dictionary<ScribeReminderKey, ScribeReminderPrevious> { [Key(T1, date)] = new(false, true, 0) };
        var plan = ScribeReminderPlanner.Plan(new[] { Pin(T1, date, true, done: false) }, prev, new HashSet<ScribeReminderKey>(), false, 0, true);
        Assert.Single(plan.Record);
        Assert.Equal(ScribeReminderLine.None, plan.Line);
    }

    [Fact]
    public void Planner_SettingChange_RecordsSilently()
    {
        var date = D(1, 1, 5);
        var prev = new Dictionary<ScribeReminderKey, ScribeReminderPrevious> { [Key(T1, date)] = new(false, false, 0) };
        var plan = ScribeReminderPlanner.Plan(new[] { Pin(T1, date, true) }, prev, new HashSet<ScribeReminderKey>(), false, 1, true);
        Assert.Single(plan.Record);
        Assert.Equal(ScribeReminderLine.None, plan.Line);
    }

    [Fact]
    public void Planner_TimeCrossing_AnnouncesWhenChatOn_AndNotWhenOff()
    {
        var date = D(1, 1, 5);
        var prev = new Dictionary<ScribeReminderKey, ScribeReminderPrevious> { [Key(T1, date)] = new(false, false, 0) };
        var pins = new[] { Pin(T1, date, true) };

        var on = ScribeReminderPlanner.Plan(pins, prev, new HashSet<ScribeReminderKey>(), false, 0, true);
        Assert.Equal(ScribeReminderLine.Single, on.Line);
        Assert.Equal(Key(T1, date), Assert.Single(on.Announce));
        Assert.Single(on.Record);

        var off = ScribeReminderPlanner.Plan(pins, prev, new HashSet<ScribeReminderKey>(), false, 0, false);
        Assert.Single(off.Record);
        Assert.Empty(off.Announce);
        Assert.Equal(ScribeReminderLine.None, off.Line);
    }

    [Fact]
    public void Planner_SeveralAtOnce_AreOneCountLine_AndOneRecordBatch()
    {
        var prev = new Dictionary<ScribeReminderKey, ScribeReminderPrevious>();
        var pins = new List<ScribeReminderPin>();
        foreach (var t in new[] { T1, T2, T3 })
        {
            var date = D(1, 1, 5);
            prev[Key(t, date)] = new(false, false, 0);
            pins.Add(Pin(t, date, true));
        }
        var plan = ScribeReminderPlanner.Plan(pins, prev, new HashSet<ScribeReminderKey>(), false, 0, true);
        Assert.Equal(3, plan.Record.Count);
        Assert.Equal(ScribeReminderLine.Count, plan.Line);
        Assert.Equal(3, plan.Count);
    }

    [Fact]
    public void Planner_RefusedRecord_DoesNotRepeatInTheSession()
    {
        var date = D(1, 1, 5);
        var sent = new HashSet<ScribeReminderKey>();
        var before = new[] { Pin(T1, date, false) };
        var first = ScribeReminderPlanner.Plan(before, NoPrev, sent, false, 0, true);

        var crossing = new[] { Pin(T1, date, true) };
        var second = ScribeReminderPlanner.Plan(crossing, first.Next, sent, false, 0, true);
        Assert.Equal(ScribeReminderLine.Single, second.Line);

        // The server refused: the pin still has no recorded date next tick, but the key is in sentKeys.
        var third = ScribeReminderPlanner.Plan(crossing, second.Next, sent, false, 0, true);
        Assert.Empty(third.Record);
        Assert.Equal(ScribeReminderLine.None, third.Line);
    }

    [Fact]
    public void Planner_ABA_InOneSession_WritesNoSecondLine()
    {
        var a = D(1, 1, 5);
        var b = D(1, 1, 20);
        var sent = new HashSet<ScribeReminderKey>();
        var prev = ScribeReminderPlanner.Plan(new[] { Pin(T1, a, false) }, NoPrev, sent, false, 0, true).Next;
        var reminded = ScribeReminderPlanner.Plan(new[] { Pin(T1, a, true) }, prev, sent, false, 0, true);
        Assert.Equal(ScribeReminderLine.Single, reminded.Line);

        // Server recorded A. Date changes to B (not yet reminding), then back to A.
        var toB = ScribeReminderPlanner.Plan(new[] { Pin(T1, b, false, reminded: a) }, reminded.Next, sent, false, 0, true);
        var backToA = ScribeReminderPlanner.Plan(new[] { Pin(T1, a, true, reminded: a) }, toB.Next, sent, false, 0, true);
        Assert.Empty(backToA.Record);
        Assert.Equal(ScribeReminderLine.None, backToA.Line);
    }

    [Fact]
    public void Planner_ABReminds_ThenA_RecordsSilently()
    {
        var a = D(1, 1, 5);
        var b = D(1, 1, 6);
        var sent = new HashSet<ScribeReminderKey>();
        var s1 = ScribeReminderPlanner.Plan(new[] { Pin(T1, a, true, reminded: a) }, NoPrev, sent, false, 0, true);
        var s2 = ScribeReminderPlanner.Plan(new[] { Pin(T1, b, false, reminded: a) }, s1.Next, sent, false, 0, true);
        var s3 = ScribeReminderPlanner.Plan(new[] { Pin(T1, b, true, reminded: a) }, s2.Next, sent, false, 0, true);
        Assert.Equal(ScribeReminderLine.Single, s3.Line);
        // B recorded server-side; the pin returns to A.
        var s4 = ScribeReminderPlanner.Plan(new[] { Pin(T1, a, true, reminded: b) }, s3.Next, sent, false, 0, true);
        Assert.Single(s4.Record);
        Assert.Equal(ScribeReminderLine.None, s4.Line);
    }

    [Fact]
    public void Planner_PinDisappears_ForgetsItsKey()
    {
        var date = D(1, 1, 5);
        var sent = new HashSet<ScribeReminderKey>();
        ScribeReminderPlanner.Plan(new[] { Pin(T1, date, true) }, NoPrev, sent, false, 0, true);
        Assert.Single(sent);
        ScribeReminderPlanner.Plan(Array.Empty<ScribeReminderPin>(), NoPrev, sent, false, 0, true);
        Assert.Empty(sent);
    }
}

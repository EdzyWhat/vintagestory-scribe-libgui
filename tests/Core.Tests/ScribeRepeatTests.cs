using Scribe.Core;

namespace Scribe.Core.Tests;

// Tests for repeat rules: the value type, the next occurrence, the completion that makes the next
// instance, the row menu entry, and the codecs.
public class ScribeRepeatTests
{
    private static ScribeDate D(int year, int month, int day) => ScribeDate.Create(year, month, day);

    private static readonly IScribeCalendarShape Nine = new UniformCalendarShape(9);

    private static ScribeRepeat Rule(ScribeRepeatUnit unit, int interval,
        ScribeRepeatEnd end = ScribeRepeatEnd.Never, ScribeDate? endDate = null, int remaining = 0)
    {
        Assert.True(ScribeRepeat.TryCreate(unit, interval, end, endDate, remaining, out var rule));
        return rule;
    }

    private static ScribeBlock Task(ScribeDate date, ScribeRepeat? rule, bool done = false, string text = "Task") =>
        new(ScribeBlockKind.Task, text, done: done, date: date, repeat: rule);

    // ---- ScribeRepeat ----

    [Theory]
    [InlineData(0)]
    [InlineData(1000)]
    [InlineData(-1)]
    public void TryCreate_RefusesAnIntervalOutOfRange(int interval) =>
        Assert.False(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, interval, ScribeRepeatEnd.Never, null, 0, out _));

    [Theory]
    [InlineData(1)]
    [InlineData(999)]
    public void TryCreate_AcceptsTheIntervalBounds(int interval) =>
        Assert.True(ScribeRepeat.TryCreate(ScribeRepeatUnit.Month, interval, ScribeRepeatEnd.Never, null, 0, out _));

    [Fact]
    public void TryCreate_RefusesBadEnds()
    {
        Assert.False(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, null, 0, out _));
        Assert.False(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 0, out _));
        Assert.False(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 1000, out _));
        Assert.False(ScribeRepeat.TryCreate((ScribeRepeatUnit)9, 1, ScribeRepeatEnd.Never, null, 0, out _));
        Assert.False(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, 1, (ScribeRepeatEnd)9, null, 0, out _));
    }

    [Fact]
    public void TryCreate_DropsFieldsTheEndDoesNotUse()
    {
        var never = Rule(ScribeRepeatUnit.Year, 1, ScribeRepeatEnd.Never, D(3, 1, 1), 5);
        Assert.Equal(ScribeRepeat.Yearly, never);
        Assert.Null(never.EndDate);
        Assert.Equal(0, never.Remaining);

        var onDate = Rule(ScribeRepeatUnit.Day, 2, ScribeRepeatEnd.OnDate, D(3, 1, 1), 5);
        Assert.Equal(0, onDate.Remaining);
        var after = Rule(ScribeRepeatUnit.Day, 2, ScribeRepeatEnd.AfterCount, D(3, 1, 1), 5);
        Assert.Null(after.EndDate);
    }

    [Fact]
    public void Presets_AreEveryOneUnitNeverEnding()
    {
        Assert.Equal(Rule(ScribeRepeatUnit.Day, 1), ScribeRepeat.Daily);
        Assert.Equal(Rule(ScribeRepeatUnit.Month, 1), ScribeRepeat.Monthly);
        Assert.Equal(Rule(ScribeRepeatUnit.Year, 1), ScribeRepeat.Yearly);
        Assert.NotEqual(ScribeRepeat.Monthly, Rule(ScribeRepeatUnit.Month, 2));
    }

    [Fact]
    public void PresetMapping_MarksTheMatchingEntry()
    {
        Assert.Equal(ScribeRepeatPreset.None, ScribeRepeatPresets.Marked(null));
        Assert.Equal(ScribeRepeatPreset.Daily, ScribeRepeatPresets.Marked(ScribeRepeat.Daily));
        Assert.Equal(ScribeRepeatPreset.Monthly, ScribeRepeatPresets.Marked(ScribeRepeat.Monthly));
        Assert.Equal(ScribeRepeatPreset.Yearly, ScribeRepeatPresets.Marked(ScribeRepeat.Yearly));
        Assert.Equal(ScribeRepeatPreset.Custom, ScribeRepeatPresets.Marked(Rule(ScribeRepeatUnit.Day, 3)));
        Assert.Equal(ScribeRepeatPreset.Custom,
            ScribeRepeatPresets.Marked(Rule(ScribeRepeatUnit.Month, 1, ScribeRepeatEnd.AfterCount, null, 5)));

        Assert.Equal(ScribeRepeat.Monthly, ScribeRepeatPresets.RuleFor(ScribeRepeatPreset.Monthly));
        Assert.Null(ScribeRepeatPresets.RuleFor(ScribeRepeatPreset.None));
        Assert.Null(ScribeRepeatPresets.RuleFor(ScribeRepeatPreset.Custom));
    }

    [Fact]
    public void ShouldApply_SkipsAChoiceThatChangesNothingOrIsAlreadySent()
    {
        Assert.False(ScribeRepeatPresets.ShouldApply(ScribeRepeat.Daily, ScribeRepeat.Daily, null, false));
        Assert.True(ScribeRepeatPresets.ShouldApply(ScribeRepeat.Daily, ScribeRepeat.Monthly, null, false));
        Assert.False(ScribeRepeatPresets.ShouldApply(ScribeRepeat.Daily, ScribeRepeat.Monthly, ScribeRepeat.Monthly, true));
        Assert.True(ScribeRepeatPresets.ShouldApply(ScribeRepeat.Daily, null, ScribeRepeat.Monthly, true));
        Assert.True(ScribeRepeatPresets.ShouldApply(ScribeRepeat.Daily, null, null, false));
    }

    [Fact]
    public void EndsBeforeTask_ComparesClampedDates()
    {
        var rule = Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, D(3, 5, 4));
        Assert.True(ScribeRepeatPresets.EndsBeforeTask(rule, D(3, 5, 5), Nine));
        Assert.False(ScribeRepeatPresets.EndsBeforeTask(rule, D(3, 5, 4), Nine));
        Assert.False(ScribeRepeatPresets.EndsBeforeTask(ScribeRepeat.Daily, D(3, 5, 5), Nine));
        // Day 25 clamps to 9 in a nine-day month, so it is the same day as 9.
        var clamped = Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, D(3, 5, 25));
        Assert.False(ScribeRepeatPresets.EndsBeforeTask(clamped, D(3, 5, 9), Nine));
    }

    // ---- Block and document ----

    [Fact]
    public void ABlock_CarriesARuleOnlyWhileDatedAndOnlyOnAPlainTask()
    {
        var undated = new ScribeBlock(ScribeBlockKind.Task, "x", repeat: ScribeRepeat.Daily);
        Assert.Null(undated.Repeat);

        var dated = Task(D(3, 5, 5), ScribeRepeat.Daily);
        Assert.Equal(ScribeRepeat.Daily, dated.Repeat);
        dated.Date = null;
        Assert.Null(dated.Repeat);

        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log", date: D(3, 5, 5), repeat: ScribeRepeat.Daily);
        var note = new ScribeBlock(ScribeBlockKind.Text, "n", date: D(3, 5, 5), repeat: ScribeRepeat.Daily);
        var assigned = new ScribeBlock(ScribeBlockKind.Task, "a", date: D(3, 5, 5), repeat: ScribeRepeat.Daily,
            assignment: new ScribeAssignment("uid", "Name"));
        Assert.Null(tracker.Repeat);
        Assert.Null(note.Repeat);
        Assert.Null(assigned.Repeat);
    }

    [Fact]
    public void TrySetTaskRepeat_RefusesWhatCannotRepeat_AcceptsAParentWithSubtasks()
    {
        var parent = Task(D(3, 5, 5), null, text: "parent");
        var child = new ScribeBlock(ScribeBlockKind.Task, "child", depth: 1, date: D(3, 5, 5));
        var checkedTask = Task(D(3, 5, 5), null, done: true);
        var undated = new ScribeBlock(ScribeBlockKind.Task, "u");
        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log", date: D(3, 5, 5));
        var doc = new ScribeDocument();
        doc.ReplaceBlocks(new[] { parent, child, checkedTask, undated, tracker });

        Assert.False(doc.TrySetTaskRepeat(child.TaskId, ScribeRepeat.Daily));
        Assert.False(doc.TrySetTaskRepeat(checkedTask.TaskId, ScribeRepeat.Daily));
        Assert.False(doc.TrySetTaskRepeat(undated.TaskId, ScribeRepeat.Daily));
        Assert.False(doc.TrySetTaskRepeat(tracker.TaskId, ScribeRepeat.Daily));
        Assert.True(doc.TrySetTaskRepeat(parent.TaskId, ScribeRepeat.Daily));
        Assert.False(doc.TrySetTaskRepeat(parent.TaskId, ScribeRepeat.Daily)); // no-op
        Assert.True(doc.TrySetTaskRepeat(parent.TaskId, null));
    }

    [Fact]
    public void ChangingTheDate_KeepsTheRule()
    {
        var block = Task(D(3, 5, 5), Rule(ScribeRepeatUnit.Day, 3, ScribeRepeatEnd.AfterCount, null, 4));
        block.Date = D(4, 1, 1);
        Assert.Equal(4, block.Repeat!.Value.Remaining);
    }

    // ---- Calendar shape ----

    private sealed class UnevenShape : IScribeCalendarShape
    {
        // Odd months have 5 days, even months 7.
        public int DaysInMonth(int year, int month) => month % 2 == 1 ? 5 : 7;
    }

    [Fact]
    public void DefaultFromOrdinal_InvertsToOrdinalOnAnUnevenShape()
    {
        IScribeCalendarShape shape = new UnevenShape();
        foreach (var date in new[] { D(1, 1, 1), D(1, 2, 7), D(1, 12, 7), D(2, 1, 1), D(37, 6, 3), D(255, 12, 7) })
            Assert.Equal(date, shape.FromOrdinal(shape.ToOrdinal(date)));
        Assert.Equal(D(1, 1, 1), shape.FromOrdinal(-5));
        Assert.Equal(D(255, 12, 7), shape.FromOrdinal(long.MaxValue / 2));
    }

    [Fact]
    public void UniformFromOrdinal_MatchesTheDefaultWalk()
    {
        IScribeCalendarShape general = new GeneralShape(9);
        foreach (var date in new[] { D(1, 1, 1), D(3, 5, 9), D(255, 12, 9) })
            Assert.Equal(Nine.FromOrdinal(Nine.ToOrdinal(date)), general.FromOrdinal(general.ToOrdinal(date)));
    }

    private sealed class GeneralShape(int days) : IScribeCalendarShape
    {
        public int DaysInMonth(int year, int month) => days;
    }

    // ---- Next occurrence ----

    [Fact]
    public void NextOccurrence_YearlySteps_ByTheYear()
    {
        var block = Task(D(3, 5, 5), ScribeRepeat.Yearly, done: true);
        Assert.Equal(D(4, 5, 5), ScribeDateRules.NextOccurrence(block, D(3, 5, 6), Nine)!.Value.Date);
        Assert.Equal(D(4, 5, 5), ScribeDateRules.NextOccurrence(block, D(3, 5, 2), Nine)!.Value.Date); // early: still one step
        Assert.Equal(D(4, 5, 5), ScribeDateRules.NextOccurrence(block, D(3, 5, 5), Nine)!.Value.Date); // on the day
        Assert.Equal(D(4, 5, 5), ScribeDateRules.NextOccurrence(block, D(4, 5, 5), Nine)!.Value.Date); // anniversary lands on today
        Assert.Equal(D(7, 5, 5), ScribeDateRules.NextOccurrence(block, D(6, 6, 1), Nine)!.Value.Date); // several skipped
    }

    [Fact]
    public void NextOccurrence_NeedsNoDoneFlag()
    {
        var block = Task(D(3, 5, 5), ScribeRepeat.Yearly, done: false);
        Assert.Equal(D(4, 5, 5), ScribeDateRules.NextOccurrence(block, D(3, 5, 6), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_CarriesTheStoredDay_AndClampsOnlyForComparison()
    {
        var block = Task(D(3, 5, 25), ScribeRepeat.Yearly);
        var next = ScribeDateRules.NextOccurrence(block, D(3, 6, 1), Nine)!.Value.Date;
        Assert.Equal(D(4, 5, 25), next);
        Assert.Equal(D(4, 5, 9), Nine.Clamp(next));
    }

    [Fact]
    public void NextOccurrence_Daily_StepsFromTheClampedDay()
    {
        // Stored day 25 clamps to 9 in a nine-day month, so the next day is the 1st of the next month.
        var block = Task(D(3, 5, 25), ScribeRepeat.Daily);
        Assert.Equal(D(3, 6, 1), ScribeDateRules.NextOccurrence(block, D(3, 5, 9), Nine)!.Value.Date);
        // Behind today: catches up to today in one go.
        var old = Task(D(1, 1, 1), ScribeRepeat.Daily);
        Assert.Equal(D(2, 3, 5), ScribeDateRules.NextOccurrence(old, D(2, 3, 5), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_EveryNDays_StaysOnItsOwnGrid()
    {
        var block = Task(D(1, 1, 1), Rule(ScribeRepeatUnit.Day, 4));
        // Occurrences are ordinals 0, 4, 8, ...; today is ordinal 10, so the next is 12 (Year 1, month 2, day 4).
        Assert.Equal(D(1, 2, 4), ScribeDateRules.NextOccurrence(block, D(1, 2, 2), Nine)!.Value.Date);
        // Today before the date still steps once.
        Assert.Equal(D(1, 1, 5), ScribeDateRules.NextOccurrence(block, D(1, 1, 1), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_Monthly_StepsAcrossYears_AndKeepsTheStoredDay()
    {
        var block = Task(D(3, 12, 20), ScribeRepeat.Monthly);
        Assert.Equal(D(4, 1, 20), ScribeDateRules.NextOccurrence(block, D(3, 12, 1), Nine)!.Value.Date);
        // Today is in a later month; the candidate for that month clamps to day 9, which is before day 9? Equal: lands on it.
        Assert.Equal(D(4, 3, 20), ScribeDateRules.NextOccurrence(block, D(4, 3, 9), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_Monthly_ACandidateInTodaysMonthBeforeTodayNeedsOneMoreStep()
    {
        // Stored day 3 in a month with 9 days: today is the 5th of month 6, the month-6 candidate (day 3) is past.
        var block = Task(D(3, 5, 3), ScribeRepeat.Monthly);
        Assert.Equal(D(3, 7, 3), ScribeDateRules.NextOccurrence(block, D(3, 6, 5), Nine)!.Value.Date);
        // And on the day itself it lands on today.
        Assert.Equal(D(3, 6, 3), ScribeDateRules.NextOccurrence(block, D(3, 6, 3), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_EveryNMonths_StaysOnItsOwnGrid()
    {
        var block = Task(D(1, 1, 5), Rule(ScribeRepeatUnit.Month, 5));
        // Occurrences: month 1, 6, 11, 16 (year 2 month 4)...
        Assert.Equal(D(2, 4, 5), ScribeDateRules.NextOccurrence(block, D(2, 2, 1), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_EveryNYears_AndALargeInterval()
    {
        var block = Task(D(1, 5, 5), Rule(ScribeRepeatUnit.Year, 3));
        Assert.Equal(D(7, 5, 5), ScribeDateRules.NextOccurrence(block, D(5, 1, 1), Nine)!.Value.Date);

        var far = Task(D(1, 5, 5), Rule(ScribeRepeatUnit.Year, 999));
        Assert.Null(ScribeDateRules.NextOccurrence(far, D(1, 5, 6), Nine)); // past the last year: ends, no throw
        var days = Task(D(1, 1, 1), Rule(ScribeRepeatUnit.Day, 999));
        Assert.Equal(Nine.FromOrdinal(999), ScribeDateRules.NextOccurrence(days, D(1, 1, 1), Nine)!.Value.Date);
    }

    [Fact]
    public void NextOccurrence_PastTheLastYear_EndsTheSeries()
    {
        var block = Task(D(ScribeDate.MaxYear, 12, 9), ScribeRepeat.Daily);
        Assert.Null(ScribeDateRules.NextOccurrence(block, D(ScribeDate.MaxYear, 12, 9), Nine));
        var yearly = Task(D(ScribeDate.MaxYear, 1, 1), ScribeRepeat.Yearly);
        Assert.Null(ScribeDateRules.NextOccurrence(yearly, D(1, 1, 1), Nine));
    }

    [Fact]
    public void NextOccurrence_AfterCount_ReducesByTheStepsTaken()
    {
        var rule = Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 10);
        var block = Task(D(1, 1, 1), rule);
        Assert.Equal(9, ScribeDateRules.NextOccurrence(block, D(1, 1, 1), Nine)!.Value.Remaining);
        // Three days late: three steps, ten remaining leaves seven... (today is day 3, so next is day 3: steps 2).
        Assert.Equal(8, ScribeDateRules.NextOccurrence(block, D(1, 1, 3), Nine)!.Value.Remaining);
        Assert.Equal(6, ScribeDateRules.NextOccurrence(block, D(1, 1, 5), Nine)!.Value.Remaining); // 4 steps
    }

    [Fact]
    public void NextOccurrence_AfterCount_EndsWhenTheCountIsUsed()
    {
        var last = Task(D(1, 1, 1), Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 1));
        Assert.Null(ScribeDateRules.NextOccurrence(last, D(1, 1, 1), Nine));
        var two = Task(D(1, 1, 1), Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 2));
        Assert.Equal(1, ScribeDateRules.NextOccurrence(two, D(1, 1, 1), Nine)!.Value.Remaining);
        Assert.Null(ScribeDateRules.NextOccurrence(two, D(1, 1, 4), Nine)); // skipped past the count
    }

    [Fact]
    public void NextOccurrence_OnDate_IsInclusiveAndUsesClampedDates()
    {
        var rule = Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, D(1, 1, 5));
        var block = Task(D(1, 1, 3), rule);
        Assert.Equal(D(1, 1, 4), ScribeDateRules.NextOccurrence(block, D(1, 1, 3), Nine)!.Value.Date);
        Assert.Equal(D(1, 1, 5), ScribeDateRules.NextOccurrence(block, D(1, 1, 5), Nine)!.Value.Date);
        Assert.Null(ScribeDateRules.NextOccurrence(block, D(1, 1, 6), Nine));

        // An end day past the month's end clamps to the month's last day.
        var clamped = Task(D(1, 1, 3), Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, D(1, 1, 200)));
        Assert.Equal(D(1, 1, 9), ScribeDateRules.NextOccurrence(clamped, D(1, 1, 9), Nine)!.Value.Date);
        Assert.Null(ScribeDateRules.NextOccurrence(clamped, D(1, 2, 1), Nine));
    }

    [Fact]
    public void NextOccurrence_ADateMovedPastTheEndDate_EndsTheSeries()
    {
        var block = Task(D(1, 1, 3), Rule(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.OnDate, D(1, 1, 5)));
        block.Date = D(1, 2, 1);
        Assert.Null(ScribeDateRules.NextOccurrence(block, D(1, 2, 1), Nine));
    }

    [Fact]
    public void NextOccurrence_NoRuleOrNotAPlainTask_IsNull()
    {
        Assert.Null(ScribeDateRules.NextOccurrence(Task(D(1, 1, 1), null), D(1, 1, 2), Nine));
        var note = new ScribeBlock(ScribeBlockKind.Text, "n", date: D(1, 1, 1));
        Assert.Null(ScribeDateRules.NextOccurrence(note, D(1, 1, 2), Nine));
    }

    // ---- Completion ----

    private static readonly ScribeDate Today = D(2, 3, 4);

    private static ScribeRepeatContext Context(ScribeDocumentPolicy? capacity = null, Guid? id = null) =>
        new(Today, Nine, () => id ?? Guid.NewGuid(), capacity ?? ScribeDocumentPolicy.Unlimited);

    private static ScribeDocument Doc(params ScribeBlock[] blocks)
    {
        var doc = new ScribeDocument();
        doc.ReplaceBlocks(blocks);
        return doc;
    }

    [Theory]
    [InlineData(ScribeCompletionPolicy.Keep, true, 3)]
    [InlineData(ScribeCompletionPolicy.Sink, true, 3)]
    [InlineData(ScribeCompletionPolicy.Unpin, true, 3)]
    [InlineData(ScribeCompletionPolicy.UnpinSink, true, 3)]
    [InlineData(ScribeCompletionPolicy.Delete, false, 2)]
    public void Completing_AMonthlyTask_InsertsTheNextInstance_UnderEveryPolicy(
        ScribeCompletionPolicy policy, bool completedStays, int blocksAfter)
    {
        var task = Task(D(1, 1, 1), ScribeRepeat.Monthly);
        var other = Task(D(1, 1, 1), null, text: "other");
        var doc = Doc(task, other);
        var id = Guid.NewGuid();

        var outcome = ScribeCompletion.ApplyLocal(doc, task.TaskId, policy, repeat: Context(id: id));

        Assert.NotNull(outcome.Inserted);
        Assert.Equal(id, outcome.Inserted!.TaskId);
        Assert.Equal(D(2, 4, 1), outcome.Inserted.Date); // first month-step on or after today (2-3-4)
        Assert.Equal(ScribeRepeat.Monthly, outcome.Inserted.Repeat);
        Assert.False(outcome.Inserted.Done);
        Assert.Equal("Task", outcome.Inserted.Text);
        Assert.Equal(completedStays, doc.FindByTaskId(task.TaskId) is not null);
        Assert.Equal(blocksAfter, doc.Blocks.Count);
        if (completedStays)
        {
            Assert.Null(task.Repeat);
            Assert.True(task.Done);
        }
        Assert.Contains(doc.Blocks, b => b.TaskId == id);
    }

    [Fact]
    public void Completing_PlacesTheInstanceBelowTheSubtasks_AndNeverAdoptsOne()
    {
        var parent = Task(D(1, 1, 1), ScribeRepeat.Monthly, text: "parent");
        var child1 = new ScribeBlock(ScribeBlockKind.Task, "c1", depth: 1);
        var child2 = new ScribeBlock(ScribeBlockKind.Task, "c2", depth: 1);
        var after = Task(D(1, 1, 1), null, text: "after");
        var doc = Doc(parent, child1, child2, after);

        var outcome = ScribeCompletion.ApplyLocal(doc, parent.TaskId, ScribeCompletionPolicy.Keep, repeat: Context());

        Assert.Equal(new[] { parent.TaskId, child1.TaskId, child2.TaskId, outcome.Inserted!.TaskId, after.TaskId },
            doc.Blocks.Select(b => b.TaskId));
        Assert.Equal(0, outcome.Inserted.Depth);
        Assert.Equal(outcome.Inserted.TaskId, doc.Blocks[3].TaskId);
        Assert.Equal((4, 4), doc.OwnedRun(3));
    }

    [Theory]
    [InlineData(ScribeSubtaskBehavior.Bound)]
    [InlineData(ScribeSubtaskBehavior.Independent)]
    [InlineData(ScribeSubtaskBehavior.DiscardChildren)]
    public void Completing_AParentUnderDelete_KeepsTheInstanceAndNeverGivesItSubtasks(ScribeSubtaskBehavior behavior)
    {
        var parent = Task(D(1, 1, 1), ScribeRepeat.Monthly, text: "parent");
        var child = new ScribeBlock(ScribeBlockKind.Task, "child", depth: 1);
        var doc = Doc(parent, child);

        var outcome = ScribeCompletion.ApplyLocal(doc, parent.TaskId, ScribeCompletionPolicy.Delete, behavior, Context());

        var instance = outcome.Inserted!;
        Assert.Null(doc.FindByTaskId(parent.TaskId));
        int at = doc.IndexOf(instance.TaskId);
        Assert.Equal(doc.Blocks.Count - 1, at); // the instance is last
        Assert.Equal((at + 1, at + 1), doc.OwnedRun(at));
        bool childKept = behavior == ScribeSubtaskBehavior.Independent;
        Assert.Equal(childKept, doc.FindByTaskId(child.TaskId) is not null);
    }

    [Fact]
    public void Completing_UnderBoundKeep_TheInstanceStartsUnchecked_AndTheChildrenAreChecked()
    {
        var parent = Task(D(1, 1, 1), ScribeRepeat.Monthly, text: "parent");
        var child = new ScribeBlock(ScribeBlockKind.Task, "child", depth: 1);
        var doc = Doc(parent, child);

        var outcome = ScribeCompletion.ApplyLocal(doc, parent.TaskId, ScribeCompletionPolicy.Keep,
            ScribeSubtaskBehavior.Bound, Context());

        Assert.True(child.Done);
        Assert.False(outcome.Inserted!.Done);
    }

    [Fact]
    public void Completing_WhatCannotRepeat_MakesNothing()
    {
        var plain = Task(D(1, 1, 1), null);
        var assigned = new ScribeBlock(ScribeBlockKind.Task, "a", date: D(1, 1, 1), repeat: ScribeRepeat.Daily,
            assignment: new ScribeAssignment("uid", "N"));
        var child = new ScribeBlock(ScribeBlockKind.Task, "c", depth: 1, date: D(1, 1, 1));
        child.Repeat = ScribeRepeat.Daily; // a subtask keeps a rule it was given before it was indented
        var parent = Task(D(1, 1, 1), null, text: "p");
        var doc = Doc(plain, assigned, parent, child);

        foreach (var id in new[] { plain.TaskId, assigned.TaskId, child.TaskId })
            Assert.Null(ScribeCompletion.ApplyLocal(doc, id, ScribeCompletionPolicy.Keep, repeat: Context()).Inserted);
        Assert.Equal(4, doc.Blocks.Count);
    }

    [Fact]
    public void Completing_AnEndedSeries_MakesNothing()
    {
        var last = Task(D(1, 1, 1), Rule(ScribeRepeatUnit.Month, 1, ScribeRepeatEnd.AfterCount, null, 1));
        var doc = Doc(last);
        var outcome = ScribeCompletion.ApplyLocal(doc, last.TaskId, ScribeCompletionPolicy.Keep, repeat: Context());
        Assert.Null(outcome.Inserted);
        Assert.False(outcome.InsertSkippedFull);
        Assert.Single(doc.Blocks);
    }

    [Theory]
    [InlineData(1, 1, 1)] // late
    [InlineData(2, 3, 4)] // on the day
    [InlineData(5, 1, 1)] // early (date in the future)
    public void Completing_EarlyOnTimeOrLate_DatesTheInstanceAfterTheOldDateAndNotBeforeToday(int y, int m, int d)
    {
        var task = Task(D(y, m, d), ScribeRepeat.Daily);
        var doc = Doc(task);
        var next = ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep, repeat: Context()).Inserted!.Date!.Value;
        Assert.True(Nine.ToOrdinal(next) > Nine.ToOrdinal(D(y, m, d)));
        Assert.True(Nine.ToOrdinal(next) >= Nine.ToOrdinal(Today));
    }

    [Fact]
    public void Rechecking_AfterAnUncheck_MakesNothing()
    {
        var task = Task(D(1, 1, 1), ScribeRepeat.Monthly);
        var doc = Doc(task);
        ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep, repeat: Context());
        ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep, repeat: Context()); // uncheck
        var again = ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep, repeat: Context());
        Assert.Null(again.Inserted);
        Assert.Equal(2, doc.Blocks.Count);
    }

    [Fact]
    public void ABlockAlreadyChecked_WithAStalePinFlag_MakesNothing()
    {
        var task = Task(D(1, 1, 1), ScribeRepeat.Monthly, done: true);
        var doc = Doc(task);
        var outcome = ScribeCompletion.ApplyGivenDone(doc, task.TaskId, nowDone: true, ScribeCompletionPolicy.Keep,
            repeat: Context());
        Assert.Null(outcome.Inserted);
        Assert.Single(doc.Blocks);
    }

    [Fact]
    public void WithoutAContext_NothingIsInserted()
    {
        var task = Task(D(1, 1, 1), ScribeRepeat.Monthly);
        var doc = Doc(task);
        Assert.Null(ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep).Inserted);
        Assert.Single(doc.Blocks);
        Assert.NotNull(task.Repeat);
    }

    [Fact]
    public void AFullDocument_SkipsTheInstance_UnderKeep_ButSwapsUnderDelete()
    {
        var capacity = new ScribeDocumentPolicy { MaxBlocks = 2 };
        var a = Task(D(1, 1, 1), ScribeRepeat.Monthly, text: "a");
        var b = Task(D(1, 1, 1), null, text: "b");

        var keepDoc = Doc(a, b);
        var kept = ScribeCompletion.ApplyLocal(keepDoc, a.TaskId, ScribeCompletionPolicy.Keep, repeat: Context(capacity));
        Assert.Null(kept.Inserted);
        Assert.True(kept.InsertSkippedFull);
        Assert.Equal(2, keepDoc.Blocks.Count);
        Assert.NotNull(a.Repeat); // not consumed

        var a2 = Task(D(1, 1, 1), ScribeRepeat.Monthly, text: "a");
        var deleteDoc = Doc(a2, Task(D(1, 1, 1), null, text: "b"));
        var swapped = ScribeCompletion.ApplyLocal(deleteDoc, a2.TaskId, ScribeCompletionPolicy.Delete, repeat: Context(capacity));
        Assert.NotNull(swapped.Inserted);
        Assert.Equal(2, deleteDoc.Blocks.Count);
    }

    [Fact]
    public void AReadOnlyHost_MakesNoInstance()
    {
        var task = Task(D(1, 1, 1), ScribeRepeat.Monthly);
        var doc = Doc(task);
        var outcome = ScribeCompletion.ApplyLocal(doc, task.TaskId, ScribeCompletionPolicy.Keep,
            repeat: Context(new ScribeDocumentPolicy { ReadOnly = true }));
        Assert.Null(outcome.Inserted);
    }

    // ---- Row menu ----

    [Fact]
    public void RowMenu_OffersRepeatOnlyOnADatedTopLevelTask_NeverOnThePinTab()
    {
        var read = ScribeRowMenuEntries.For(ScribeRowMenuView.Read, false, true, false, canDate: true, hasDate: true,
            allowRepeat: true, isSubtask: false);
        Assert.Contains(ScribeRowMenuAction.Repeat, read);

        var sub = ScribeRowMenuEntries.For(ScribeRowMenuView.Read, false, true, false, canDate: true, hasDate: true,
            allowRepeat: true, isSubtask: true);
        Assert.DoesNotContain(ScribeRowMenuAction.Repeat, sub);
        Assert.Contains(ScribeRowMenuAction.ChangeDate, sub);

        var undated = ScribeRowMenuEntries.For(ScribeRowMenuView.Read, false, true, false, canDate: true, hasDate: false);
        Assert.DoesNotContain(ScribeRowMenuAction.Repeat, undated);

        var pinTab = ScribeRowMenuEntries.For(ScribeRowMenuView.PinTab, false, true, true, canDate: true, hasDate: true,
            allowRepeat: true);
        Assert.DoesNotContain(ScribeRowMenuAction.Repeat, pinTab);
    }

    // ---- Codecs ----

    private static ScribeDocument Sample(ScribeRepeat? rule)
    {
        var doc = Doc(Task(D(3, 5, 25), rule), new ScribeBlock(ScribeBlockKind.Task, "Undated"));
        return doc;
    }

    public static IEnumerable<object?[]> Rules()
    {
        yield return new object?[] { null };
        yield return new object?[] { ScribeRepeat.Daily };
        yield return new object?[] { ScribeRepeat.Monthly };
        yield return new object?[] { ScribeRepeat.Yearly };
        yield return new object?[] { Rule(ScribeRepeatUnit.Day, 14, ScribeRepeatEnd.AfterCount, null, 4) };
        yield return new object?[] { Rule(ScribeRepeatUnit.Month, 2, ScribeRepeatEnd.OnDate, D(9, 1, 30)) };
    }

    [Theory]
    [MemberData(nameof(Rules))]
    public void BinaryCodec_RoundTripsTheRule(ScribeRepeat? rule)
    {
        Assert.True(ScribeDocumentCodec.TryDeserialize(ScribeDocumentCodec.Serialize(Sample(rule)), out var back));
        Assert.Equal(rule, back!.Blocks[0].Repeat);
        Assert.Equal(D(3, 5, 25), back.Blocks[0].Date);
        Assert.Equal("Undated", back.Blocks[1].Text);
    }

    [Theory]
    [MemberData(nameof(Rules))]
    public void JsonCodec_RoundTripsTheRule(ScribeRepeat? rule)
    {
        Assert.True(ScribeDocumentJsonCodec.TryDeserialize(ScribeDocumentJsonCodec.Serialize(Sample(rule)), out var back));
        Assert.Equal(rule, back!.Blocks[0].Repeat);
    }

    [Theory]
    [MemberData(nameof(Rules))]
    public void TsvCodec_RoundTripsTheRule(ScribeRepeat? rule)
    {
        Assert.True(ScribeDocumentTsvCodec.TryDeserialize(ScribeDocumentTsvCodec.Serialize(Sample(rule)), out var back));
        Assert.Equal(rule, back!.Blocks[0].Repeat);
    }

    [Fact]
    public void TsvCodec_WritesTheDocumentedSuffixes()
    {
        string yearly = ScribeDocumentTsvCodec.Serialize(Sample(ScribeRepeat.Yearly));
        Assert.Contains("date:3-5-25,yearly", yearly);
        string every = ScribeDocumentTsvCodec.Serialize(Sample(Rule(ScribeRepeatUnit.Day, 14, ScribeRepeatEnd.AfterCount, null, 4)));
        Assert.Contains("date:3-5-25,repeat:14d,count:4", every);
        string until = ScribeDocumentTsvCodec.Serialize(Sample(Rule(ScribeRepeatUnit.Month, 2, ScribeRepeatEnd.OnDate, D(9, 1, 30))));
        Assert.Contains("date:3-5-25,repeat:2m,until:9-1-30", until);
    }

    [Theory]
    [InlineData("date:3-5-25,repeat:0d")]
    [InlineData("date:3-5-25,repeat:1000d")]
    [InlineData("date:3-5-25,repeat:2x")]
    [InlineData("date:3-5-25,repeat:2d,count:0")]
    [InlineData("date:3-5-25,repeat:2d,until:nope")]
    public void TsvCodec_AnInvalidRule_LoadsDatedWithoutARule(string special)
    {
        string tsv = "Type\tDone\tText\tSpecial\tCount\tDepth\ntask\t\tChop wood\t" + special + "\t\t0\n";
        Assert.True(ScribeDocumentTsvCodec.TryDeserialize(tsv, out var doc));
        Assert.Equal(D(3, 5, 25), doc!.Blocks[0].Date);
        Assert.Null(doc.Blocks[0].Repeat);
    }

    [Fact]
    public void JsonCodec_ReadsTheLegacyYearlyFlag_AndDropsInvalidRules()
    {
        string legacy = """{ "v": 3, "blocks": [ { "kind": "task", "text": "t", "date": "3-5-25", "repeatYearly": true } ] }""";
        Assert.True(ScribeDocumentJsonCodec.TryDeserialize(legacy, out var doc));
        Assert.Equal(ScribeRepeat.Yearly, doc!.Blocks[0].Repeat);

        foreach (string repeat in new[]
        {
            """{ "every": 0, "unit": "day" }""", """{ "every": 1000, "unit": "day" }""", """{ "every": 2, "unit": "week" }""",
            """{ "every": 2, "unit": "day", "count": 0 }""", """{ "every": 2, "unit": "day", "until": "nope" }""",
            """{ "unit": "day" }""", "5",
        })
        {
            string json = "{ \"v\": 3, \"blocks\": [ { \"kind\": \"task\", \"text\": \"t\", \"date\": \"3-5-25\", \"repeat\": " + repeat + " } ] }";
            Assert.True(ScribeDocumentJsonCodec.TryDeserialize(json, out var back));
            Assert.Equal(D(3, 5, 25), back!.Blocks[0].Date);
            Assert.Null(back.Blocks[0].Repeat);
        }
    }

    // ---- Binary layout ----

    /// <summary>Writes a one-block v14 (or older, depending on <paramref name="version"/>) Task document whose
    /// block carries a date and the stored v14 repeat bool.</summary>
    private static byte[] OlderBlob(byte version, ScribeBlockKind kind, bool assigned, bool hasDate, bool repeatBool)
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write(version);
            w.Write(Guid.NewGuid().ToByteArray());
            w.Write(1);
            w.Write(Guid.NewGuid().ToByteArray());
            w.Write((byte)kind);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("Task");
            w.Write(kind == ScribeBlockKind.Tracker); // hasTargetItemCode
            if (kind == ScribeBlockKind.Tracker) w.Write("game:log");
            w.Write(1);
            w.Write(0);
            w.Write(false); // hasLinkTarget
            w.Write(false); // hasLinkLabel
            w.Write("");
            w.Write(assigned); // hasAssignment
            if (assigned)
            {
                w.Write("uid");
                w.Write((byte)ScribeAssignmentState.Accepted);
                w.Write("");
                w.Write(false);
                w.Write("target");
            }
            w.Write(false); // hasLinkDescription
            w.Write(false); // hasExtraInfo
            w.Write(false); // hasAssignedTimestamp
            w.Write(hasDate);
            if (hasDate)
            {
                w.Write(3);
                w.Write((byte)5);
                w.Write((byte)25);
                w.Write(repeatBool);
            }
            w.Write("Title");
        }
        return ms.ToArray();
    }

    [Fact]
    public void V14Blob_ATrueRepeatBoolOnATask_BecomesYearly()
    {
        Assert.True(ScribeDocumentCodec.TryDeserialize(OlderBlob(14, ScribeBlockKind.Task, false, true, true), out var doc));
        Assert.Equal(ScribeRepeat.Yearly, doc!.Blocks[0].Repeat);
        Assert.True(ScribeDocumentCodec.IsPriorVersion(OlderBlob(14, ScribeBlockKind.Task, false, true, true)));
    }

    [Fact]
    public void V14Blob_ATrueBoolOnATrackerAnAssignedBlockOrAnUndatedBlock_YieldsNoRule()
    {
        Assert.True(ScribeDocumentCodec.TryDeserialize(OlderBlob(14, ScribeBlockKind.Tracker, false, true, true), out var tracker));
        Assert.Null(tracker!.Blocks[0].Repeat);
        Assert.Equal(D(3, 5, 25), tracker.Blocks[0].Date);
        Assert.True(ScribeDocumentCodec.TryDeserialize(OlderBlob(14, ScribeBlockKind.Task, true, true, true), out var assigned));
        Assert.Null(assigned!.Blocks[0].Repeat);
        Assert.True(ScribeDocumentCodec.TryDeserialize(OlderBlob(14, ScribeBlockKind.Task, false, false, true), out var undated));
        Assert.Null(undated!.Blocks[0].Repeat);
    }

    [Fact]
    public void V14Blob_AFalseBool_YieldsNoRule()
    {
        Assert.True(ScribeDocumentCodec.TryDeserialize(OlderBlob(14, ScribeBlockKind.Task, false, true, false), out var doc));
        Assert.Null(doc!.Blocks[0].Repeat);
    }

    [Fact]
    public void ANewerBlob_IsRefused()
    {
        byte[] bytes = ScribeDocumentCodec.Serialize(Sample(ScribeRepeat.Daily));
        bytes[4] = 16;
        Assert.False(ScribeDocumentCodec.TryDeserialize(bytes, out _));
    }

    /// <summary>Builds a v15 one-block document with a hand-written repeat record.</summary>
    private static byte[] V15Blob(bool dateValid, Action<BinaryWriter> writeRecord, bool trueBool = false)
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)15);
            w.Write(Guid.NewGuid().ToByteArray());
            w.Write(2);
            for (int i = 0; i < 2; i++)
            {
                w.Write(Guid.NewGuid().ToByteArray());
                w.Write((byte)ScribeBlockKind.Task);
                w.Write(false);
                w.Write(0);
                w.Write(false);
                w.Write(i == 0 ? "Task" : "Second");
                w.Write(false);
                w.Write(1);
                w.Write(0);
                w.Write(false);
                w.Write(false);
                w.Write("");
                w.Write(false);
                w.Write(false);
                w.Write(false);
                w.Write(false);
                if (i == 0)
                {
                    w.Write(true);
                    w.Write(dateValid ? 3 : 0);
                    w.Write((byte)5);
                    w.Write((byte)25);
                    w.Write(trueBool);
                    writeRecord(w);
                }
                else
                {
                    w.Write(false);
                }
            }
            w.Write("Title");
        }
        return ms.ToArray();
    }

    [Fact]
    public void V15Blob_AValidRecord_IsRead_AndTheV14BoolIsIgnored()
    {
        byte[] bytes = V15Blob(true, w =>
        {
            w.Write(true);
            w.Write((byte)ScribeRepeatUnit.Day);
            w.Write((ushort)3);
            w.Write((byte)ScribeRepeatEnd.AfterCount);
            w.Write(false);
            w.Write(7);
        }, trueBool: true);
        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var doc));
        Assert.Equal(Rule(ScribeRepeatUnit.Day, 3, ScribeRepeatEnd.AfterCount, null, 7), doc!.Blocks[0].Repeat);
        Assert.Equal("Second", doc.Blocks[1].Text);
    }

    [Fact]
    public void V15Blob_ATrueBoolWithNoRecord_YieldsNoRule()
    {
        Assert.True(ScribeDocumentCodec.TryDeserialize(V15Blob(true, w => w.Write(false), trueBool: true), out var doc));
        Assert.Null(doc!.Blocks[0].Repeat);
    }

    [Theory]
    [InlineData(9, 1, 0, 0)]    // unknown unit
    [InlineData(0, 0, 0, 0)]    // interval 0
    [InlineData(0, 1000, 0, 0)] // interval 1000
    [InlineData(0, 1, 9, 0)]    // unknown end
    [InlineData(0, 1, 2, 0)]    // After with remaining 0
    public void V15Blob_AnInvalidRecord_LoadsAsNoRule_AndTheRestReads(int unit, int interval, int end, int remaining)
    {
        byte[] bytes = V15Blob(true, w =>
        {
            w.Write(true);
            w.Write((byte)unit);
            w.Write((ushort)interval);
            w.Write((byte)end);
            w.Write(false);
            w.Write(remaining);
        });
        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var doc));
        Assert.Null(doc!.Blocks[0].Repeat);
        Assert.Equal(D(3, 5, 25), doc.Blocks[0].Date);
        Assert.Equal("Second", doc.Blocks[1].Text);
    }

    [Fact]
    public void V15Blob_OnDateWithoutAnEndDate_LoadsAsNoRule()
    {
        byte[] bytes = V15Blob(true, w =>
        {
            w.Write(true);
            w.Write((byte)0);
            w.Write((ushort)1);
            w.Write((byte)ScribeRepeatEnd.OnDate);
            w.Write(false);
            w.Write(0);
        });
        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var doc));
        Assert.Null(doc!.Blocks[0].Repeat);
    }

    [Fact]
    public void V15Blob_AnInvalidDateWithARecord_LoadsUndated_AndStaysAligned()
    {
        byte[] bytes = V15Blob(false, w =>
        {
            w.Write(true);
            w.Write((byte)0);
            w.Write((ushort)1);
            w.Write((byte)ScribeRepeatEnd.Never);
            w.Write(false);
            w.Write(0);
        });
        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var doc));
        Assert.Null(doc!.Blocks[0].Date);
        Assert.Null(doc.Blocks[0].Repeat);
        Assert.Equal("Second", doc.Blocks[1].Text);
    }

    [Fact]
    public void V15_GoldenBytes_ForAMonthlyRecord()
    {
        var doc = Doc(Task(D(3, 5, 25), Rule(ScribeRepeatUnit.Month, 2, ScribeRepeatEnd.AfterCount, null, 4)));
        byte[] bytes = ScribeDocumentCodec.Serialize(doc);
        // The repeat record is the last thing before the title: hasRepeat, unit, interval(ushort), end,
        // hasEndDate, remaining(int), then the length-prefixed title.
        byte[] tail = { 1, 1, 2, 0, 2, 0, 4, 0, 0, 0 };
        byte[] titleBytes = System.Text.Encoding.UTF8.GetBytes(doc.Title);
        int titleStart = bytes.Length - titleBytes.Length - 1; // a short title has a one-byte length prefix
        Assert.Equal(tail, bytes[(titleStart - tail.Length)..titleStart]);
    }
}

public class ScribeRepeatPillTextTests
{
    private static ScribeRepeat Rule(ScribeRepeatUnit unit, int interval)
    {
        Assert.True(ScribeRepeat.TryCreate(unit, interval, ScribeRepeatEnd.Never, null, 0, out var rule));
        return rule;
    }

    [Theory]
    [InlineData(ScribeRepeatUnit.Day, 1, "scribe-repeat-daily", 1)]
    [InlineData(ScribeRepeatUnit.Month, 1, "scribe-repeat-monthly", 1)]
    [InlineData(ScribeRepeatUnit.Year, 1, "scribe-repeat-yearly", 1)]
    [InlineData(ScribeRepeatUnit.Day, 14, "scribe-repeat-pill-days", 14)]
    [InlineData(ScribeRepeatUnit.Month, 2, "scribe-repeat-pill-months", 2)]
    [InlineData(ScribeRepeatUnit.Year, 999, "scribe-repeat-pill-years", 999)]
    public void PillText_UsesTheUnitWordForOneAndEveryNOtherwise(ScribeRepeatUnit unit, int interval, string key, int count)
    {
        Assert.Equal(new ScribeRepeatPillText(key, count), ScribeRepeatPresets.PillText(Rule(unit, interval)));
    }

    [Fact]
    public void PillText_IgnoresTheEndRule()
    {
        Assert.True(ScribeRepeat.TryCreate(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.AfterCount, null, 5, out var ending));
        Assert.Equal("scribe-repeat-daily", ScribeRepeatPresets.PillText(ending).LangKey);
    }
}

public class ScribeRepeatDraftTests
{
    private static ScribeDate D(int year, int month, int day) => ScribeDate.Create(year, month, day);
    private static readonly IScribeCalendarShape Nine = new UniformCalendarShape(9);

    [Theory]
    [InlineData("1000", 5, 999)]
    [InlineData("0", 5, 1)]
    [InlineData("-4", 5, 1)]
    [InlineData("12", 5, 12)]
    [InlineData("", 5, 5)]
    [InlineData("abc", 5, 5)]
    [InlineData(null, 5, 5)]
    [InlineData("99999999999999999999", 5, 5)]
    public void ClampNumber_ClampsOrKeepsThePreviousValue(string? text, int previous, int expected) =>
        Assert.Equal(expected, ScribeRepeatDraft.ClampNumber(text, previous));

    [Fact]
    public void From_NoRule_StartsEveryOneMonthEndingNever()
    {
        var draft = ScribeRepeatDraft.From(null, D(3, 5, 5));
        Assert.True(draft.TryBuild(D(3, 5, 5), Nine, out var rule, out _));
        Assert.Equal(ScribeRepeat.Monthly, rule);
    }

    [Fact]
    public void From_ARule_ShowsItsRemainingCount_AndRebuildsIt()
    {
        var current = new ScribeRepeatDraft { Unit = ScribeRepeatUnit.Day, Interval = 14, End = ScribeRepeatEnd.AfterCount, Count = 4 };
        Assert.True(current.TryBuild(D(1, 1, 1), Nine, out var rule, out _));
        var draft = ScribeRepeatDraft.From(rule, D(1, 1, 1));
        Assert.Equal(4, draft.Count);
        Assert.Equal(14, draft.Interval);
        Assert.True(draft.TryBuild(D(1, 1, 1), Nine, out var again, out _));
        Assert.Equal(rule, again);
    }

    [Fact]
    public void TryBuild_RefusesAnEndDateBeforeTheTask()
    {
        var draft = new ScribeRepeatDraft { End = ScribeRepeatEnd.OnDate, EndDate = D(3, 5, 4) };
        Assert.False(draft.TryBuild(D(3, 5, 5), Nine, out _, out bool before));
        Assert.True(before);
        Assert.True(draft.TryBuild(D(3, 5, 4), Nine, out var rule, out before));
        Assert.False(before);
        Assert.Equal(D(3, 5, 4), rule.EndDate);
    }
}

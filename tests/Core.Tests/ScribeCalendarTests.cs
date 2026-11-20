using Scribe.Core;

namespace Scribe.Core.Tests;

// Tests for the calendar block's Core: the list filters and ordering, the month view model, and the
// Delete-becomes-Sink policy flag (calendar-block and scribe-document-policy specs).
public class ScribeCalendarTests
{
    private static ScribeDate D(int year, int month, int day) => ScribeDate.Create(year, month, day);

    private static ScribeBlock Task(ScribeDate? date, bool done = false, string text = "Task", int depth = 0) =>
        new(ScribeBlockKind.Task, text, done: done, depth: depth, date: date);

    private static readonly UniformCalendarShape Shape = new(8);
    private static readonly ScribeDate Today = D(3, 5, 4);

    private static bool In(ScribeBlock b, ScribeCalendarFilter f) => ScribeCalendarFilterRules.Matches(b, f, Today, Shape);

    // ---- tracker and link rows ----

    [Fact]
    public void TrackerAndLink_BucketOntoTheirDay_AndFollowTheStatusFilters()
    {
        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:flax", targetQuantity: 40, date: D(3, 5, 2));
        var link = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:flax", date: D(3, 5, 2));
        var craft = new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:flax", date: D(3, 5, 2));
        var blocks = new[] { tracker, link, craft };

        var month = ScribeCalendarMonth.Build(3, 5, blocks, Today, Shape);
        Assert.Equal(new[] { 0, 1 }, month.Days[1].BlockIndices);

        Assert.True(In(tracker, ScribeCalendarFilter.Overdue));
        Assert.True(In(link, ScribeCalendarFilter.Past));
        Assert.False(In(craft, ScribeCalendarFilter.Past));
        Assert.True(In(craft, ScribeCalendarFilter.Undated));
        Assert.Equal(new[] { 0, 1 }, ScribeCalendarFilterRules.Ordered(blocks, ScribeCalendarFilter.Overdue, Today, Shape));
    }

    [Fact]
    public void ADocumentHoldingDatedTrackersAndLinks_RoundTripsThroughJsonAndClassifies()
    {
        var doc = new ScribeDocument();
        doc.AppendExternalBlock(new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:flax",
            targetQuantity: 40, date: D(3, 5, 4), repeatYearly: true));
        doc.AppendExternalBlock(new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:flax", date: D(3, 5, 6)));

        Assert.True(ScribeDocumentJsonCodec.TryDeserialize(ScribeDocumentJsonCodec.Serialize(doc), out var loaded));
        Assert.Equal(D(3, 5, 4), loaded!.Blocks[0].Date);
        Assert.Equal(D(3, 5, 6), loaded.Blocks[1].Date);
        Assert.True(In(loaded.Blocks[0], ScribeCalendarFilter.Today));
        Assert.True(In(loaded.Blocks[1], ScribeCalendarFilter.Upcoming));

        loaded.Blocks[0].Done = true;
        Assert.Null(ScribeDateRules.NextOccurrence(loaded.Blocks[0], D(3, 6, 1), Shape));
    }

    // ---- filters ----

    [Fact]
    public void Filters_ChipAndFilterAgree_DueToday()
    {
        var task = Task(Today);
        Assert.True(In(task, ScribeCalendarFilter.Today));
        Assert.False(In(task, ScribeCalendarFilter.Upcoming));
        Assert.False(In(task, ScribeCalendarFilter.Past));
        Assert.False(In(task, ScribeCalendarFilter.Overdue));
        Assert.True(In(task, ScribeCalendarFilter.Incomplete));
        Assert.False(In(task, ScribeCalendarFilter.Undated));
    }

    [Fact]
    public void Filters_Overdue_NeedsPastAndNotDone()
    {
        var overdue = Task(D(3, 5, 2));
        var donePast = Task(D(3, 5, 2), done: true);
        var tomorrow = Task(D(3, 5, 5));
        Assert.True(In(overdue, ScribeCalendarFilter.Overdue));
        Assert.True(In(overdue, ScribeCalendarFilter.Past));
        Assert.False(In(donePast, ScribeCalendarFilter.Overdue));
        Assert.True(In(donePast, ScribeCalendarFilter.Past));
        Assert.True(In(donePast, ScribeCalendarFilter.Completed));
        Assert.False(In(tomorrow, ScribeCalendarFilter.Overdue));
        Assert.True(In(tomorrow, ScribeCalendarFilter.Upcoming));
    }

    [Fact]
    public void Filters_UndatedAndAll()
    {
        var undated = Task(null);
        Assert.True(In(undated, ScribeCalendarFilter.Undated));
        Assert.True(In(undated, ScribeCalendarFilter.Incomplete));
        Assert.False(In(undated, ScribeCalendarFilter.Today));
        Assert.True(In(undated, ScribeCalendarFilter.All));
    }

    [Fact]
    public void Filters_NotesAreOnlyUnderAllAndUndated_EvenWithAStoredDate()
    {
        var note = new ScribeBlock(ScribeBlockKind.Text, "Note", date: Today);
        foreach (var filter in ScribeCalendarFilterRules.All)
        {
            bool expected = filter is ScribeCalendarFilter.All or ScribeCalendarFilter.Undated;
            Assert.Equal(expected, In(note, filter));
        }
    }

    [Fact]
    public void Filters_ClampedDateComparesAtItsClampedDay()
    {
        // Day 30 in an 8-day month is the 8th; today is the 4th, so it is upcoming.
        Assert.True(In(Task(D(3, 5, 30)), ScribeCalendarFilter.Upcoming));
        Assert.False(In(Task(D(3, 5, 30)), ScribeCalendarFilter.Today));
        // Today is the 4th; with today on the clamped last day, the same stored date is due today.
        Assert.True(ScribeCalendarFilterRules.Matches(Task(D(3, 5, 30)), ScribeCalendarFilter.Today, D(3, 5, 8), Shape));
    }

    [Fact]
    public void Count_CountsMatchingBlocks()
    {
        var blocks = new[] { Task(Today), Task(D(3, 5, 6)), Task(null), Task(D(3, 5, 1), done: true) };
        Assert.Equal(4, ScribeCalendarFilterRules.Count(blocks, ScribeCalendarFilter.All, Today, Shape));
        Assert.Equal(1, ScribeCalendarFilterRules.Count(blocks, ScribeCalendarFilter.Completed, Today, Shape));
        Assert.Equal(1, ScribeCalendarFilterRules.Count(blocks, ScribeCalendarFilter.Undated, Today, Shape));
    }

    // ---- ordering ----

    [Fact]
    public void Ordered_DatedEarliestFirstThenUndated_TiesKeepDocumentOrder()
    {
        var blocks = new[]
        {
            Task(D(3, 5, 9), text: "a"),   // 0
            Task(null, text: "b"),         // 1
            Task(D(3, 5, 2), text: "c"),   // 2
            Task(D(3, 5, 9), text: "d"),   // 3
            Task(D(2, 12, 8), text: "e"),  // 4
            Task(null, text: "f"),         // 5
        };
        var order = ScribeCalendarFilterRules.Ordered(blocks, ScribeCalendarFilter.All, Today, Shape);
        Assert.Equal(new[] { 4, 2, 0, 3, 1, 5 }, order);
    }

    [Fact]
    public void Ordered_AppliesTheFilter()
    {
        var blocks = new[] { Task(D(3, 5, 9)), Task(D(3, 5, 1)), Task(null) };
        var order = ScribeCalendarFilterRules.Ordered(blocks, ScribeCalendarFilter.Overdue, Today, Shape);
        Assert.Equal(new[] { 1 }, order);
    }

    [Fact]
    public void Ordered_SubtasksAreListedLikeTasks()
    {
        var blocks = new[] { Task(null), Task(D(3, 5, 5), depth: 1) };
        var order = ScribeCalendarFilterRules.Ordered(blocks, ScribeCalendarFilter.All, Today, Shape);
        Assert.Equal(new[] { 1, 0 }, order);
    }

    // ---- month model ----

    [Theory]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(30)]
    public void Month_HasOneDayPerWorldDay(int daysPerMonth)
    {
        var shape = new UniformCalendarShape(daysPerMonth);
        var month = ScribeCalendarMonth.Build(3, 5, Array.Empty<ScribeBlock>(), Today, shape);
        Assert.Equal(daysPerMonth, month.Days.Count);
        Assert.Equal(1, month.Days[0].Day);
        Assert.Equal(daysPerMonth, month.Days[^1].Day);
    }

    [Fact]
    public void Month_MarksTodayAndHidesTodayButton_OnTodaysMonth()
    {
        var month = ScribeCalendarMonth.Build(3, 5, Array.Empty<ScribeBlock>(), Today, Shape);
        Assert.True(month.IsTodaysMonth);
        Assert.Equal(new[] { 4 }, month.Days.Where(d => d.IsToday).Select(d => d.Day));
    }

    [Fact]
    public void Month_OtherMonth_HasNoTodayAndShowsTodayButton()
    {
        var month = ScribeCalendarMonth.Build(3, 6, Array.Empty<ScribeBlock>(), Today, Shape);
        Assert.False(month.IsTodaysMonth);
        Assert.DoesNotContain(month.Days, d => d.IsToday);
        var sameMonthOtherYear = ScribeCalendarMonth.Build(4, 5, Array.Empty<ScribeBlock>(), Today, Shape);
        Assert.False(sameMonthOtherYear.IsTodaysMonth);
    }

    [Fact]
    public void Month_BucketsBlocksByClampedDate_InDocumentOrder()
    {
        var blocks = new[]
        {
            Task(D(3, 5, 2)),                 // 0 -> day 2
            Task(D(3, 5, 30)),                // 1 -> clamped to day 8
            Task(D(3, 6, 2)),                 // 2 -> another month
            Task(D(3, 5, 2), done: true),     // 3 -> day 2
            Task(null),                       // 4 -> undated
            new(ScribeBlockKind.Text, "n", date: D(3, 5, 3)), // 5 -> a note, never shown
            Task(D(3, 5, 8), depth: 1),       // 6 -> subtask on day 8
        };
        var month = ScribeCalendarMonth.Build(3, 5, blocks, Today, Shape);
        Assert.Equal(new[] { 0, 3 }, month.Days[1].BlockIndices);
        Assert.Equal(new[] { 1, 6 }, month.Days[7].BlockIndices);
        Assert.Empty(month.Days[2].BlockIndices);
    }

    [Fact]
    public void Month_TodayClampsInAShorterMonth()
    {
        var month = ScribeCalendarMonth.Build(3, 5, Array.Empty<ScribeBlock>(), D(3, 5, 30), Shape);
        Assert.True(month.Days[^1].IsToday);
    }

    [Fact]
    public void Month_OutOfRangeViewIsClamped()
    {
        var month = ScribeCalendarMonth.Build(0, 14, Array.Empty<ScribeBlock>(), Today, Shape);
        Assert.Equal(1, month.Year);
        Assert.Equal(12, month.Month);
    }

    [Theory]
    [InlineData(3, 5, 3, 4)]
    [InlineData(3, 1, 2, 12)]
    [InlineData(1, 1, 1, 1)]
    public void Previous_MovesOneMonthAndStopsAtYearOne(int year, int month, int expectedYear, int expectedMonth) =>
        Assert.Equal((expectedYear, expectedMonth), ScribeCalendarMonth.Previous(year, month));

    [Theory]
    [InlineData(3, 5, 3, 6)]
    [InlineData(3, 12, 4, 1)]
    [InlineData(ScribeDate.MaxYear, 12, ScribeDate.MaxYear, 12)]
    public void Next_MovesOneMonthAndStopsAtTheMaximumYear(int year, int month, int expectedYear, int expectedMonth) =>
        Assert.Equal((expectedYear, expectedMonth), ScribeCalendarMonth.Next(year, month));

    [Theory]
    [InlineData(1, 1)]
    [InlineData(6, 3)]
    [InlineData(7, 3)]
    [InlineData(9, 3)]
    [InlineData(10, 4)]
    [InlineData(12, 4)]
    [InlineData(30, 6)]
    [InlineData(31, 6)]
    public void ColumnsFor_MakesTheGridSquareish(int days, int expectedColumns) =>
        Assert.Equal(expectedColumns, ScribeCalendarMonth.ColumnsFor(days));

    [Theory]
    [InlineData(0, 3, 0, 0)]
    [InlineData(3, 3, 3, 0)]
    [InlineData(4, 3, 2, 2)]
    [InlineData(9, 3, 2, 7)]
    [InlineData(2, 1, 0, 2)]
    public void Fit_ReservesTheLastLineForTheOverflowCount(int tasks, int lines, int shown, int hidden) =>
        Assert.Equal((shown, hidden), ScribeCalendarMonth.Fit(tasks, lines));

    // ---- adding a dated task ----

    [Fact]
    public void TryAddDatedTask_InsertsADatedPlainTaskAtTheIndex()
    {
        var doc = new ScribeDocument();
        doc.AddTask("a");
        doc.AddTask("b");
        Assert.True(doc.TryAddDatedTask("  Plant flax ", D(3, 5, 9), 1));
        var block = doc.Blocks[1];
        Assert.Equal(ScribeBlockKind.Task, block.Kind);
        Assert.Equal("Plant flax", block.Text);
        Assert.Equal(D(3, 5, 9), block.Date);
        Assert.False(block.RepeatYearly);
        Assert.Equal(0, block.Depth);
        Assert.Equal(new[] { "a", "Plant flax", "b" }, doc.Blocks.Select(x => x.Text));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TryAddDatedTask_RefusesBlankText(string? text)
    {
        var doc = new ScribeDocument();
        Assert.False(doc.TryAddDatedTask(text, D(3, 5, 9), 0));
        Assert.Empty(doc.Blocks);
    }

    [Fact]
    public void TryAddDatedTask_ClipsOverLongTextAndRefusesBadIndex()
    {
        var doc = new ScribeDocument();
        Assert.True(doc.TryAddDatedTask(new string('x', ScribeDocumentCodec.MaxTaskTextLength + 50), D(3, 5, 9), 0));
        Assert.Equal(ScribeDocumentCodec.MaxTaskTextLength, doc.Blocks[0].Text.Length);
        Assert.False(doc.TryAddDatedTask("late", D(3, 5, 9), 5));
        Assert.Single(doc.Blocks);
    }

    [Fact]
    public void TryAddDatedTask_IsNotCappedByTheCalendarPolicy()
    {
        var policy = ScribeDocumentPolicy.Unlimited with { DeleteBecomesSink = true };
        var doc = new ScribeDocument();
        for (int i = 0; i < 300; i++) Assert.True(doc.TryAddDatedTask("t" + i, D(3, 5, 9), doc.Blocks.Count));
        Assert.True(policy.CanAdd(doc.BlockCount));
    }

    // ---- adding dated Tracker, Link and Craft blocks ----

    private static ScribeBlock Tracker(string code, int qty = 1, int depth = 0) =>
        new(ScribeBlockKind.Tracker, "", depth: depth, targetItemCode: code, targetQuantity: qty);

    [Fact]
    public void TryAddDatedBlocks_AddsADatedTrackerUnderAFreshId()
    {
        var doc = new ScribeDocument();
        doc.AddTask("a");
        var source = Tracker("game:flax", 4);
        Assert.True(doc.TryAddDatedBlocks(new[] { source }, D(3, 5, 9), 0));
        var added = doc.Blocks[0];
        Assert.Equal(ScribeBlockKind.Tracker, added.Kind);
        Assert.Equal("game:flax", added.TargetItemCode);
        Assert.Equal(4, added.TargetQuantity);
        Assert.Equal(D(3, 5, 9), added.Date);
        Assert.False(added.RepeatYearly);
        Assert.NotEqual(source.TaskId, added.TaskId);
        Assert.Equal("a", doc.Blocks[1].Text);
    }

    [Fact]
    public void TryAddDatedBlocks_AddsADatedItemLinkAndGuidePageLink()
    {
        var doc = new ScribeDocument();
        var item = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:flax");
        var page = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: ScribeLinkTarget.ForPage("intro"), linkLabel: "Intro");
        Assert.True(doc.TryAddDatedBlocks(new[] { item }, D(3, 5, 9), 0));
        Assert.True(doc.TryAddDatedBlocks(new[] { page }, D(3, 5, 9), 1));
        Assert.All(doc.Blocks, b => Assert.Equal(D(3, 5, 9), b.Date));
        Assert.Equal("Intro", doc.Blocks[1].LinkLabel);
    }

    [Fact]
    public void TryAddDatedBlocks_CraftParentStaysUndated_AndItsIngredientsAreDated()
    {
        var doc = new ScribeDocument();
        var blocks = new[]
        {
            new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:bread", recipeSignature: "sig"),
            Tracker("game:flour", 2, depth: 1),
            Tracker("game:water", 1, depth: 1),
            new ScribeBlock(ScribeBlockKind.Text, "bake it", depth: 1),
        };
        Assert.True(doc.TryAddDatedBlocks(blocks, D(3, 5, 9), 0));
        Assert.Equal(4, doc.Blocks.Count);
        Assert.Null(doc.Blocks[0].Date);
        Assert.Equal("sig", doc.Blocks[0].RecipeSignature);
        Assert.Equal(D(3, 5, 9), doc.Blocks[1].Date);
        Assert.Equal(D(3, 5, 9), doc.Blocks[2].Date);
        Assert.Null(doc.Blocks[3].Date);
        Assert.Equal(new[] { 0, 1, 1, 1 }, doc.Blocks.Select(b => b.Depth));
    }

    [Fact]
    public void TryAddDatedBlocks_RefusesWhatItDoesNotAccept()
    {
        var doc = new ScribeDocument();
        var date = D(3, 5, 9);
        Assert.False(doc.TryAddDatedBlocks(null, date, 0));
        Assert.False(doc.TryAddDatedBlocks(Array.Empty<ScribeBlock>(), date, 0));
        Assert.False(doc.TryAddDatedBlocks(new[] { Task(null) }, date, 0));
        Assert.False(doc.TryAddDatedBlocks(new[] { new ScribeBlock(ScribeBlockKind.Text, "n") }, date, 0));
        Assert.False(doc.TryAddDatedBlocks(new[] { Tracker("game:flax", depth: 1) }, date, 0));
        Assert.False(doc.TryAddDatedBlocks(
            new[] { new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: ScribeLinkTarget.ForQuest("vsquest", "q1")) }, date, 0));
        Assert.False(doc.TryAddDatedBlocks(new[] { Tracker("game:flax") }, date, 3));
        Assert.False(doc.TryAddDatedBlocks(
            Enumerable.Range(0, ScribeDocument.MaxDatedBlocksPerAdd + 1).Select(i => Tracker("game:flax")).ToList(), date, 0));
        Assert.Empty(doc.Blocks);
    }

    [Fact]
    public void TryAddDatedBlocks_RefusesAnIngredientUnderANonCraft()
    {
        var doc = new ScribeDocument();
        Assert.False(doc.TryAddDatedBlocks(new[] { Tracker("game:flax"), Tracker("game:flour", depth: 1) }, D(3, 5, 9), 0));
        Assert.Empty(doc.Blocks);
    }

    // ---- Delete becomes Sink ----

    [Theory]
    [InlineData(ScribeCompletionPolicy.Delete, ScribeCompletionPolicy.Sink)]
    [InlineData(ScribeCompletionPolicy.Sink, ScribeCompletionPolicy.Sink)]
    [InlineData(ScribeCompletionPolicy.Unpin, ScribeCompletionPolicy.Unpin)]
    [InlineData(ScribeCompletionPolicy.Keep, ScribeCompletionPolicy.Keep)]
    [InlineData(ScribeCompletionPolicy.UnpinSink, ScribeCompletionPolicy.UnpinSink)]
    public void EffectiveCompletionPolicy_FlaggedHost_OnlyDeleteChanges(ScribeCompletionPolicy given, ScribeCompletionPolicy expected)
    {
        var policy = ScribeDocumentPolicy.Unlimited with { DeleteBecomesSink = true };
        Assert.Equal(expected, policy.EffectiveCompletionPolicy(given));
    }

    [Theory]
    [InlineData(ScribeCompletionPolicy.Delete)]
    [InlineData(ScribeCompletionPolicy.Sink)]
    [InlineData(ScribeCompletionPolicy.Unpin)]
    [InlineData(ScribeCompletionPolicy.Keep)]
    [InlineData(ScribeCompletionPolicy.UnpinSink)]
    public void EffectiveCompletionPolicy_UnflaggedHost_ChangesNothing(ScribeCompletionPolicy given)
    {
        Assert.Equal(given, ScribeDocumentPolicy.Unlimited.EffectiveCompletionPolicy(given));
        Assert.Equal(given, ScribeDocumentPolicy.Tablet.EffectiveCompletionPolicy(given));
        Assert.Equal(given, ScribeDocumentPolicy.UneditableTablet.EffectiveCompletionPolicy(given));
    }

    [Fact]
    public void ExistingPresets_DoNotFlagDeleteBecomesSink()
    {
        Assert.False(ScribeDocumentPolicy.Unlimited.DeleteBecomesSink);
        Assert.False(ScribeDocumentPolicy.Tablet.DeleteBecomesSink);
        Assert.False(ScribeDocumentPolicy.UneditableTablet.DeleteBecomesSink);
    }
}

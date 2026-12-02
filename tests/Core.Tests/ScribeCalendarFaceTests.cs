using Scribe.Core;

namespace Scribe.Core.Tests;

// The Calendar block face's Core: geometry, which days carry a dot, the cache key, the shared texture cache and
// the per-frame budget (calendar-block-face spec).
public class ScribeCalendarFaceTests
{
    private static ScribeDate D(int year, int month, int day) => ScribeDate.Create(year, month, day);

    private static ScribeBlock Task(ScribeDate? date, bool done = false) =>
        new(ScribeBlockKind.Task, "Task", done: done, date: date);

    private static ScribeCalendarFace Face(int daysPerMonth, ScribeDate today, params ScribeBlock[] blocks) =>
        ScribeCalendarFace.Build(blocks, today, new UniformCalendarShape(daysPerMonth), "en");

    [Theory]
    [InlineData(9)]
    [InlineData(12)]
    [InlineData(30)]
    [InlineData(64)]
    [InlineData(200)]
    public void EveryCell_LiesInsideTheFaceAreaBelowTheHeader(int days)
    {
        var face = Face(days, D(2, 3, 1));

        Assert.Equal(days, face.Cells.Count);
        foreach (var cell in face.Cells)
        {
            Assert.True(cell.Width > 0 && cell.Height > 0);
            Assert.True(cell.X >= 0 && cell.X + cell.Width <= 1.0001f);
            Assert.True(cell.Y >= face.Header.Height && cell.Y + cell.Height <= 1.0001f);
        }
    }

    [Theory]
    [InlineData(9)]
    [InlineData(30)]
    [InlineData(64)]
    public void Cells_AreSeparatedAndDoNotOverlap(int days)
    {
        var face = Face(days, D(2, 3, 1));
        for (int i = 0; i < face.Cells.Count; i++)
            for (int j = i + 1; j < face.Cells.Count; j++)
            {
                var a = face.Cells[i];
                var b = face.Cells[j];
                bool apart = a.X + a.Width <= b.X || b.X + b.Width <= a.X
                    || a.Y + a.Height <= b.Y || b.Y + b.Height <= a.Y;
                Assert.True(apart, $"cells {i} and {j} touch or overlap");
            }
    }

    [Fact]
    public void Cells_FillInReadingOrderFromTheTopLeft()
    {
        var face = Face(9, D(1, 1, 1));
        Assert.True(face.Cells[0].X < face.Cells[1].X);
        Assert.Equal(face.Cells[0].Y, face.Cells[1].Y);
        Assert.True(face.Cells[3].Y > face.Cells[0].Y);
        Assert.Equal(face.Cells[0].X, face.Cells[3].X);
    }

    [Fact]
    public void SeveralRowsOnOneDay_MarkItOnce()
    {
        var face = Face(9, D(2, 3, 1), Task(D(2, 3, 6)), Task(D(2, 3, 6)), Task(D(2, 3, 6)));
        Assert.Equal(new[] { 6 }, face.Key.MarkedDays);
    }

    [Fact]
    public void UndatedOtherMonthAndNoteRows_DoNotMark()
    {
        var face = Face(9, D(2, 3, 1),
            Task(null),
            Task(D(2, 4, 5)),
            Task(D(3, 3, 5)),
            new ScribeBlock(ScribeBlockKind.Text, "n", date: D(2, 3, 2)));
        Assert.Empty(face.Key.MarkedDays);
    }

    [Fact]
    public void ADatedCraft_MarksItsDay()
    {
        var face = Face(9, D(2, 3, 1),
            new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:flax", date: D(2, 3, 2)));
        Assert.Equal(new[] { 2 }, face.Key.MarkedDays);
    }

    [Fact]
    public void TrackersLinksAndCompletedRows_Mark()
    {
        var face = Face(9, D(2, 3, 1),
            new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:flax", targetQuantity: 4, date: D(2, 3, 2)),
            new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:flax", date: D(2, 3, 3)),
            Task(D(2, 3, 4), done: true));
        Assert.Equal(new[] { 2, 3, 4 }, face.Key.MarkedDays);
    }

    [Fact]
    public void ADayPastTheMonthEnd_MarksTheLastDay()
    {
        var face = Face(30, D(2, 3, 1), Task(D(2, 3, 31)));
        Assert.Equal(new[] { 30 }, face.Key.MarkedDays);
    }

    [Fact]
    public void ADateBeyondTheLastYear_ShowsWhatTheMonthViewShows()
    {
        var shape = new UniformCalendarShape(9);
        var today = D(ScribeDate.MaxYear, 12, 9);
        var face = ScribeCalendarFace.Build(Array.Empty<ScribeBlock>(), today, shape, "en");
        var view = ScribeCalendarMonth.Build(today.Year, today.Month, Array.Empty<ScribeBlock>(), today, shape);

        Assert.Equal(view.Year, face.Year);
        Assert.Equal(view.Month, face.Month);
        Assert.Equal(view.Days.Single(d => d.IsToday).Day, face.Today);
    }

    [Fact]
    public void Today_IsTheWorldsDayOfTheCurrentMonth_AndMarksCanCoincideWithIt()
    {
        var face = Face(9, D(2, 3, 4), Task(D(2, 3, 4)));
        Assert.Equal(4, face.Today);
        Assert.True(face.IsMarked(4));
    }

    [Fact]
    public void AnEmptyDocument_HasGridAndTodayButNoMarks()
    {
        var face = Face(9, D(2, 3, 4));
        Assert.Equal(9, face.Cells.Count);
        Assert.Empty(face.Key.MarkedDays);
    }

    [Fact]
    public void Keys_AreEqualForEqualFacesAndDistinctOtherwise()
    {
        var a = Face(9, D(2, 3, 4), Task(D(2, 3, 6))).Key;
        var same = Face(9, D(2, 3, 4), Task(D(2, 3, 6)), Task(D(2, 3, 6))).Key;
        var otherDay = Face(9, D(2, 3, 4), Task(D(2, 3, 7))).Key;
        var otherToday = Face(9, D(2, 3, 5), Task(D(2, 3, 6))).Key;
        var otherLanguage = ScribeCalendarFace.Build(new[] { Task(D(2, 3, 6)) }, D(2, 3, 4), new UniformCalendarShape(9), "fr").Key;

        Assert.Equal(a, same);
        Assert.Equal(a.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(a, otherDay);
        Assert.NotEqual(a, otherToday);
        Assert.NotEqual(a, otherLanguage);
    }

    [Fact]
    public void Keys_StayDistinctForMarksBeyondTheThirtySecondDay()
    {
        var low = Face(64, D(2, 3, 1), Task(D(2, 3, 2))).Key;
        var high = Face(64, D(2, 3, 1), Task(D(2, 3, 34))).Key;
        var both = Face(64, D(2, 3, 1), Task(D(2, 3, 2)), Task(D(2, 3, 34))).Key;

        Assert.NotEqual(low, high);
        Assert.NotEqual(low, both);
        Assert.NotEqual(high, both);
    }

    // ---- shared texture cache ----

    [Theory]
    [InlineData(9, true)]
    [InlineData(11, true)]
    [InlineData(12, false)]
    [InlineData(30, false)]
    public void Numbers_OnlyBelowTwelveDays(int days, bool expected)
    {
        var face = Face(days, D(2, 3, 1));
        Assert.Equal(expected, face.ShowsNumbers);
    }

    private sealed class Handle : IDisposable
    {
        public bool Disposed;
        public void Dispose() => Disposed = true;
    }

    [Fact]
    public void IdenticalKeys_ShareOneHandle_AndDifferentKeysDoNot()
    {
        var cache = new ScribeRefCountedCache<ScribeCalendarFaceKey, Handle>();
        var a = Face(9, D(2, 3, 4), Task(D(2, 3, 6))).Key;
        var same = Face(9, D(2, 3, 4), Task(D(2, 3, 6))).Key;
        var other = Face(9, D(2, 3, 4), Task(D(2, 3, 7))).Key;
        int created = 0;
        Handle Make() { created++; return new Handle(); }

        var first = cache.Acquire(a, Make);
        var second = cache.Acquire(same, Make);
        var third = cache.Acquire(other, Make);

        Assert.Same(first, second);
        Assert.NotSame(first, third);
        Assert.Equal(2, created);
    }

    [Fact]
    public void TheLastRelease_DisposesTheHandle()
    {
        var cache = new ScribeRefCountedCache<string, Handle>();
        var handle = cache.Acquire("k", () => new Handle());
        cache.Acquire("k", () => new Handle());

        cache.Release("k");
        Assert.False(handle.Disposed);
        cache.Release("k");
        Assert.True(handle.Disposed);
        Assert.Equal(0, cache.Count);
    }

    [Fact]
    public void ReleasingTheOldKeyAfterAKeyChange_FreesTheOldHandle()
    {
        var cache = new ScribeRefCountedCache<string, Handle>();
        var old = cache.Acquire("day4", () => new Handle());
        var fresh = cache.Acquire("day5", () => new Handle());
        cache.Release("day4");

        Assert.True(old.Disposed);
        Assert.False(fresh.Disposed);
        Assert.Equal(1, cache.Count);
    }

    [Fact]
    public void ReleasingAnUnknownKey_IsIgnored_AndClearDisposesEverything()
    {
        var cache = new ScribeRefCountedCache<string, Handle>();
        cache.Release("missing");
        var a = cache.Acquire("a", () => new Handle());
        var b = cache.Acquire("b", () => new Handle());

        cache.Clear();

        Assert.True(a.Disposed && b.Disposed);
        Assert.Equal(0, cache.Count);
    }

    // ---- per-frame budget ----

    [Fact]
    public void TheBudget_RefusesThe33rdTakeInAFrame_AndResetsNextFrame()
    {
        var budget = new ScribePerFrameBudget(32);
        for (int i = 0; i < 32; i++) Assert.True(budget.TryTake());
        Assert.False(budget.TryTake());

        budget.NextFrame();
        Assert.True(budget.TryTake());
    }
}

public class ScribeFaceAreaTests
{
    [Fact]
    public void AValidArea_IsKept_WithADefaultDepthOfZero()
    {
        var area = ScribeFaceArea.TryCreate(3, 3, 10, 10, null);
        Assert.Equal(new ScribeFaceArea(3, 3, 10, 10, 0), area);
    }

    [Theory]
    [InlineData(null, 3f, 10f, 10f)]
    [InlineData(3f, 3f, 0f, 10f)]
    [InlineData(3f, 3f, 10f, -1f)]
    [InlineData(3f, 3f, float.NaN, 10f)]
    public void AMissingOrEmptyArea_DrawsNoFace(float? x, float? y, float? width, float? height)
    {
        Assert.Null(ScribeFaceArea.TryCreate(x, y, width, height, 1f));
    }
}

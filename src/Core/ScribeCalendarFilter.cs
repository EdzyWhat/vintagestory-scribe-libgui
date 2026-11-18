namespace Scribe.Core;

/// <summary>The Calendar view's list filters, in pill order.</summary>
public enum ScribeCalendarFilter : byte
{
    All,
    Today,
    Upcoming,
    Past,
    Overdue,
    Completed,
    Incomplete,
    Undated,
}

/// <summary>
/// Which <see cref="ScribeCalendarFilter"/> a block belongs to, and the order the Calendar list shows its
/// blocks in. Dated means <see cref="ScribeDateRules.ShowsDate"/>: a note, tracker or quest objective
/// counts as undated even if it carries a stored date.
///
/// <para>Today, Upcoming and Past compare the block's clamped date with today, whether or not the block is
/// done. Overdue is Past and not done, matching the date chip. A block that is due today is therefore under
/// Today and under none of Upcoming, Past or Overdue.</para>
/// </summary>
public static class ScribeCalendarFilterRules
{
    /// <summary>Every filter, in pill order.</summary>
    public static readonly IReadOnlyList<ScribeCalendarFilter> All = Enum.GetValues<ScribeCalendarFilter>();

    /// <summary>Whether <paramref name="block"/> is listed under <paramref name="filter"/>.</summary>
    public static bool Matches(ScribeBlock block, ScribeCalendarFilter filter, ScribeDate today, IScribeCalendarShape shape)
    {
        if (filter == ScribeCalendarFilter.All) return true;

        bool dated = ScribeDateRules.ShowsDate(block);
        if (filter == ScribeCalendarFilter.Undated) return !dated;
        if (filter == ScribeCalendarFilter.Completed) return block.IsCompletable && block.Done;
        if (filter == ScribeCalendarFilter.Incomplete) return block.IsCompletable && !block.Done;
        if (!dated) return false;

        int difference = shape.ToOrdinal(block.Date!.Value) - shape.ToOrdinal(today);
        return filter switch
        {
            ScribeCalendarFilter.Today => difference == 0,
            ScribeCalendarFilter.Upcoming => difference > 0,
            ScribeCalendarFilter.Past => difference < 0,
            ScribeCalendarFilter.Overdue => difference < 0 && !block.Done,
            _ => false,
        };
    }

    /// <summary>The number of blocks listed under <paramref name="filter"/>.</summary>
    public static int Count(IReadOnlyList<ScribeBlock> blocks, ScribeCalendarFilter filter, ScribeDate today,
        IScribeCalendarShape shape)
    {
        int count = 0;
        foreach (var block in blocks)
            if (Matches(block, filter, today, shape)) count++;
        return count;
    }

    /// <summary>
    /// Indices into <paramref name="blocks"/> of the blocks under <paramref name="filter"/>, dated blocks
    /// first by clamped date (earliest first), then undated blocks; ties keep document order.
    /// </summary>
    public static IReadOnlyList<int> Ordered(IReadOnlyList<ScribeBlock> blocks, ScribeCalendarFilter filter,
        ScribeDate today, IScribeCalendarShape shape)
    {
        var rows = new List<(int Index, bool Dated, int Ordinal)>();
        for (int i = 0; i < blocks.Count; i++)
        {
            if (!Matches(blocks[i], filter, today, shape)) continue;
            bool dated = ScribeDateRules.ShowsDate(blocks[i]);
            rows.Add((i, dated, dated ? shape.ToOrdinal(blocks[i].Date!.Value) : 0));
        }
        // List.Sort is unstable, so the document index breaks ties.
        rows.Sort((a, b) =>
        {
            if (a.Dated != b.Dated) return a.Dated ? -1 : 1;
            int byDate = a.Ordinal.CompareTo(b.Ordinal);
            return byDate != 0 ? byDate : a.Index.CompareTo(b.Index);
        });
        return rows.Select(r => r.Index).ToList();
    }
}

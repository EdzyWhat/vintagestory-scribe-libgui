namespace Scribe.Core;

/// <summary>A rectangle in face-area fractions: (0, 0) is the top left of the face area and (1, 1) the bottom
/// right, so the same geometry fits any face size.</summary>
public readonly record struct ScribeFaceRect(float X, float Y, float Width, float Height);

/// <summary>
/// Everything that decides how a Calendar's face looks. Equal keys draw identical faces, so the key is what
/// the texture cache shares on. The marked days are a sorted list compared by value, so two documents with
/// different marks never share a key however many days a month has.
/// </summary>
public sealed class ScribeCalendarFaceKey : IEquatable<ScribeCalendarFaceKey>
{
    public int Year { get; }
    public int Month { get; }
    public int Today { get; }
    public int DaysPerMonth { get; }
    public string Language { get; }

    /// <summary>The days (1-based) with at least one row, ascending and without duplicates.</summary>
    public IReadOnlyList<int> MarkedDays { get; }

    public ScribeCalendarFaceKey(int year, int month, int today, IReadOnlyList<int> markedDays, int daysPerMonth,
        string language)
    {
        Year = year;
        Month = month;
        Today = today;
        MarkedDays = markedDays;
        DaysPerMonth = daysPerMonth;
        Language = language;
    }

    public bool Equals(ScribeCalendarFaceKey? other) =>
        other is not null && Year == other.Year && Month == other.Month && Today == other.Today
        && DaysPerMonth == other.DaysPerMonth && Language == other.Language
        && MarkedDays.SequenceEqual(other.MarkedDays);

    public override bool Equals(object? obj) => Equals(obj as ScribeCalendarFaceKey);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Year);
        hash.Add(Month);
        hash.Add(Today);
        hash.Add(DaysPerMonth);
        hash.Add(Language);
        foreach (int day in MarkedDays) hash.Add(day);
        return hash.ToHashCode();
    }
}

/// <summary>
/// The face of a placed Calendar: the header band, one empty rectangle per day of the current month, the
/// highlighted today rectangle and the days that carry a dot. It reuses the month view's model, so the face
/// and the dialog agree on which day is today and which days hold rows. Pure; the Mod layer only draws it.
/// </summary>
public sealed class ScribeCalendarFace
{
    /// <summary>The header band's share of the face height.</summary>
    public const float HeaderShare = 0.22f;

    /// <summary>The empty margin left and right of the grid, as a share of the face width.</summary>
    public const float SideMarginShare = 0.03f;

    /// <summary>The empty margin below the grid, as a share of the face height.</summary>
    public const float BottomMarginShare = 0.03f;

    /// <summary>The gap between rectangles, as a share of the smaller cell pitch.</summary>
    private const float GapShare = 0.12f;

    /// <summary>The dot's diameter as a share of the smaller cell side.</summary>
    private const float DotShare = 0.4f;

    /// <summary>Numbers are drawn in the cells only when the month has fewer days than this; longer months
    /// have cells too small to read a number in.</summary>
    public const int NumberedBelowDays = 12;

    public ScribeCalendarFaceKey Key { get; }

    /// <summary>The band across the top that holds the month name and year.</summary>
    public ScribeFaceRect Header { get; }

    /// <summary>One rectangle per day, in reading order from the top left (index 0 is day 1).</summary>
    public IReadOnlyList<ScribeFaceRect> Cells { get; }

    /// <summary>The dot's diameter in face-area fractions of the face's width and height respectively.</summary>
    public float DotWidth { get; }
    public float DotHeight { get; }

    public int Year => Key.Year;
    public int Month => Key.Month;

    private ScribeCalendarFace(ScribeCalendarFaceKey key, ScribeFaceRect header, IReadOnlyList<ScribeFaceRect> cells,
        float dotWidth, float dotHeight)
    {
        Key = key;
        Header = header;
        Cells = cells;
        DotWidth = dotWidth;
        DotHeight = dotHeight;
    }

    /// <summary>The 1-based day to highlight.</summary>
    public int Today => Key.Today;

    /// <summary>True when each cell carries its day number.</summary>
    public bool ShowsNumbers => Key.DaysPerMonth < NumberedBelowDays;

    public bool IsMarked(int day) => Key.MarkedDays.Contains(day);

    /// <summary>Builds the face for today's month of <paramref name="today"/> in <paramref name="blocks"/>.</summary>
    public static ScribeCalendarFace Build(IReadOnlyList<ScribeBlock> blocks, ScribeDate today, IScribeCalendarShape shape,
        string language)
    {
        var shown = shape.Clamp(today);
        var month = ScribeCalendarMonth.Build(shown.Year, shown.Month, blocks, shown, shape);

        var marked = new List<int>();
        int todayDay = 1;
        foreach (var day in month.Days)
        {
            if (day.BlockIndices.Count > 0) marked.Add(day.Day);
            if (day.IsToday) todayDay = day.Day;
        }

        int dayCount = month.Days.Count;
        var key = new ScribeCalendarFaceKey(month.Year, month.Month, todayDay, marked, dayCount, language);
        var (cells, dotW, dotH) = Layout(dayCount);
        return new ScribeCalendarFace(key, new ScribeFaceRect(0f, 0f, 1f, HeaderShare), cells, dotW, dotH);
    }

    /// <summary>The key alone, for the cheap per-frame "did anything change" check.</summary>
    public static ScribeCalendarFaceKey KeyFor(IReadOnlyList<ScribeBlock> blocks, ScribeDate today,
        IScribeCalendarShape shape, string language) => Build(blocks, today, shape, language).Key;

    private static (IReadOnlyList<ScribeFaceRect> Cells, float DotWidth, float DotHeight) Layout(int dayCount)
    {
        int columns = ScribeCalendarMonth.ColumnsFor(dayCount);
        int rows = (dayCount + columns - 1) / columns;
        float gridTop = HeaderShare;
        float pitchX = (1f - 2f * SideMarginShare) / columns;
        float pitchY = (1f - gridTop - BottomMarginShare) / rows;
        float gap = Math.Min(pitchX, pitchY) * GapShare;

        var cells = new ScribeFaceRect[dayCount];
        for (int i = 0; i < dayCount; i++)
        {
            int column = i % columns;
            int row = i / columns;
            cells[i] = new ScribeFaceRect(SideMarginShare + column * pitchX + gap / 2f, gridTop + row * pitchY + gap / 2f,
                pitchX - gap, pitchY - gap);
        }

        float side = Math.Min(pitchX - gap, pitchY - gap) * DotShare;
        // The face is normally square; keep the dot round if the grid's pitches differ.
        return (cells, side, side);
    }
}

namespace Scribe.Core;

/// <summary>The unit a repeat steps by.</summary>
public enum ScribeRepeatUnit : byte
{
    Day = 0,
    Month = 1,
    Year = 2,
}

/// <summary>When a repeat stops.</summary>
public enum ScribeRepeatEnd : byte
{
    /// <summary>The series never ends.</summary>
    Never = 0,

    /// <summary>No occurrence after <see cref="ScribeRepeat.EndDate"/> (inclusive).</summary>
    OnDate = 1,

    /// <summary>The series ends after <see cref="ScribeRepeat.Remaining"/> more occurrences, counting the
    /// block's current dated occurrence as the first.</summary>
    AfterCount = 2,
}

/// <summary>
/// A repeat rule: a cadence (every <see cref="Interval"/> days, months or years) and an end rule. An immutable
/// value in normal form: <see cref="Remaining"/> is 0 unless the end is <see cref="ScribeRepeatEnd.AfterCount"/>,
/// and <see cref="EndDate"/> is null unless it is <see cref="ScribeRepeatEnd.OnDate"/>. Build one through
/// <see cref="TryCreate"/> so equal rules compare equal and codecs round-trip exactly.
/// </summary>
public readonly record struct ScribeRepeat
{
    /// <summary>Lowest and highest accepted interval, and highest accepted occurrence count.</summary>
    public const int MinInterval = 1;
    public const int MaxInterval = 999;
    public const int MaxCount = 999;

    public ScribeRepeatUnit Unit { get; }
    public int Interval { get; }
    public ScribeRepeatEnd End { get; }
    public ScribeDate? EndDate { get; }
    public int Remaining { get; }

    private ScribeRepeat(ScribeRepeatUnit unit, int interval, ScribeRepeatEnd end, ScribeDate? endDate, int remaining)
    {
        Unit = unit;
        Interval = interval;
        End = end;
        EndDate = endDate;
        Remaining = remaining;
    }

    /// <summary>Every day, never ending.</summary>
    public static ScribeRepeat Daily { get; } = new(ScribeRepeatUnit.Day, 1, ScribeRepeatEnd.Never, null, 0);

    /// <summary>Every month, never ending.</summary>
    public static ScribeRepeat Monthly { get; } = new(ScribeRepeatUnit.Month, 1, ScribeRepeatEnd.Never, null, 0);

    /// <summary>Every year, never ending.</summary>
    public static ScribeRepeat Yearly { get; } = new(ScribeRepeatUnit.Year, 1, ScribeRepeatEnd.Never, null, 0);

    /// <summary>
    /// Builds a rule. Returns false for an unknown unit or end, an interval outside 1..999, an
    /// <see cref="ScribeRepeatEnd.OnDate"/> end with no date, or an <see cref="ScribeRepeatEnd.AfterCount"/> end
    /// whose count is outside 1..999. A date or count the end does not use is dropped, giving the normal form.
    /// </summary>
    public static bool TryCreate(ScribeRepeatUnit unit, int interval, ScribeRepeatEnd end, ScribeDate? endDate,
        int remaining, out ScribeRepeat repeat)
    {
        repeat = default;
        if (!Enum.IsDefined(unit) || !Enum.IsDefined(end)) return false;
        if (interval < MinInterval || interval > MaxInterval) return false;
        switch (end)
        {
            case ScribeRepeatEnd.OnDate:
                if (endDate is null) return false;
                repeat = new ScribeRepeat(unit, interval, end, endDate, 0);
                return true;
            case ScribeRepeatEnd.AfterCount:
                if (remaining < 1 || remaining > MaxCount) return false;
                repeat = new ScribeRepeat(unit, interval, end, null, remaining);
                return true;
            default:
                repeat = new ScribeRepeat(unit, interval, end, null, 0);
                return true;
        }
    }

    /// <summary>This cadence and end kind with a different remaining count (After N only); other rules are
    /// returned unchanged.</summary>
    public ScribeRepeat WithRemaining(int remaining) =>
        End == ScribeRepeatEnd.AfterCount ? new ScribeRepeat(Unit, Interval, End, null, remaining) : this;

    /// <summary>True when this is exactly <see cref="Daily"/>, <see cref="Monthly"/> or <see cref="Yearly"/>.</summary>
    public bool IsPreset => this == Daily || this == Monthly || this == Yearly;
}

/// <summary>The choices the Repeat submenu lists.</summary>
public enum ScribeRepeatPreset
{
    /// <summary>No rule.</summary>
    None,
    Daily,
    Monthly,
    Yearly,

    /// <summary>Any other rule, chosen in the Custom window.</summary>
    Custom,
}

/// <summary>The language key and interval of a repeat pill's words; see <see cref="ScribeRepeatPresets.PillText"/>.</summary>
public readonly record struct ScribeRepeatPillText(string LangKey, int Count);

/// <summary>Maps the Repeat submenu's presets to rules and back, and the checks its apply paths share.</summary>
public static class ScribeRepeatPresets
{
    /// <summary>The rule a preset applies (null for <see cref="ScribeRepeatPreset.None"/> and
    /// <see cref="ScribeRepeatPreset.Custom"/>). A preset never ends.</summary>
    public static ScribeRepeat? RuleFor(ScribeRepeatPreset preset) => preset switch
    {
        ScribeRepeatPreset.Daily => ScribeRepeat.Daily,
        ScribeRepeatPreset.Monthly => ScribeRepeat.Monthly,
        ScribeRepeatPreset.Yearly => ScribeRepeat.Yearly,
        _ => null,
    };

    /// <summary>The entry the submenu marks for <paramref name="rule"/>: None for no rule, a preset for exactly
    /// that rule, else Custom.</summary>
    public static ScribeRepeatPreset Marked(ScribeRepeat? rule) =>
        rule is not { } r ? ScribeRepeatPreset.None
        : r == ScribeRepeat.Daily ? ScribeRepeatPreset.Daily
        : r == ScribeRepeat.Monthly ? ScribeRepeatPreset.Monthly
        : r == ScribeRepeat.Yearly ? ScribeRepeatPreset.Yearly
        : ScribeRepeatPreset.Custom;

    /// <summary>The words a repeat pill shows for <paramref name="rule"/>: the unit's preset word (Daily, Monthly,
    /// Yearly) for an interval of 1, else "Every N days/months/years". The end rule is not shown. The key is a
    /// language key without its domain; <see cref="ScribeRepeatPillText.Count"/> is the interval, the one argument
    /// of an "Every N ..." template.</summary>
    public static ScribeRepeatPillText PillText(ScribeRepeat rule) => (rule.Unit, rule.Interval) switch
    {
        (ScribeRepeatUnit.Day, 1) => new("scribe-repeat-daily", 1),
        (ScribeRepeatUnit.Month, 1) => new("scribe-repeat-monthly", 1),
        (ScribeRepeatUnit.Year, 1) => new("scribe-repeat-yearly", 1),
        (ScribeRepeatUnit.Day, _) => new("scribe-repeat-pill-days", rule.Interval),
        (ScribeRepeatUnit.Month, _) => new("scribe-repeat-pill-months", rule.Interval),
        _ => new("scribe-repeat-pill-years", rule.Interval),
    };

    /// <summary>Whether choosing <paramref name="requested"/> should be sent: it differs from
    /// <paramref name="current"/> and from the choice <paramref name="pending"/> already sent and not yet
    /// answered, so two quick clicks on one preset apply once.</summary>
    public static bool ShouldApply(ScribeRepeat? current, ScribeRepeat? requested, ScribeRepeat? pending, bool hasPending) =>
        requested != current && !(hasPending && requested == pending);

    /// <summary>Whether <paramref name="rule"/>'s On a date end is before <paramref name="taskDate"/> (clamped
    /// ordinals), which the Custom window refuses. False for any other end.</summary>
    public static bool EndsBeforeTask(ScribeRepeat rule, ScribeDate taskDate, IScribeCalendarShape shape) =>
        rule.End == ScribeRepeatEnd.OnDate && rule.EndDate is { } end && shape.ToOrdinal(end) < shape.ToOrdinal(taskDate);
}

/// <summary>
/// The Custom repeat window's working state: the fields the player edits and the rules for turning them into a
/// <see cref="ScribeRepeat"/>. Numbers are clamped into 1 to 999; a number that is empty or not numeric keeps its
/// previous value.
/// </summary>
public sealed class ScribeRepeatDraft
{
    public ScribeRepeatUnit Unit { get; set; } = ScribeRepeatUnit.Month;
    public int Interval { get; set; } = 1;
    public ScribeRepeatEnd End { get; set; } = ScribeRepeatEnd.Never;
    public ScribeDate EndDate { get; set; }
    public int Count { get; set; } = 1;

    /// <summary>True while the end-date picker is showing inside the window.</summary>
    public bool PickerOpen { get; set; }

    /// <summary>The window's starting state: <paramref name="current"/> when the task has a rule (an After N end
    /// shows the remaining count), else every 1 month ending never. A new On a date end starts on
    /// <paramref name="taskDate"/>.</summary>
    public static ScribeRepeatDraft From(ScribeRepeat? current, ScribeDate taskDate)
    {
        var draft = new ScribeRepeatDraft { EndDate = taskDate };
        if (current is not { } rule) return draft;
        draft.Unit = rule.Unit;
        draft.Interval = rule.Interval;
        draft.End = rule.End;
        if (rule.EndDate is { } end) draft.EndDate = end;
        if (rule.End == ScribeRepeatEnd.AfterCount) draft.Count = rule.Remaining;
        return draft;
    }

    /// <summary>The number <paramref name="text"/> clamped into 1 to 999, or <paramref name="previous"/> when it is
    /// empty or not a number.</summary>
    public static int ClampNumber(string? text, int previous) =>
        long.TryParse(text?.Trim(), System.Globalization.NumberStyles.AllowLeadingSign,
            System.Globalization.CultureInfo.InvariantCulture, out long value)
            ? (int)Math.Clamp(value, ScribeRepeat.MinInterval, ScribeRepeat.MaxInterval)
            : previous;

    /// <summary>The rule these fields describe. Returns false (with <paramref name="endBeforeTask"/> set) when an
    /// On a date end is before <paramref name="taskDate"/>, which the window refuses.</summary>
    public bool TryBuild(ScribeDate taskDate, IScribeCalendarShape shape, out ScribeRepeat rule, out bool endBeforeTask)
    {
        endBeforeTask = false;
        rule = default;
        int interval = Math.Clamp(Interval, ScribeRepeat.MinInterval, ScribeRepeat.MaxInterval);
        int count = Math.Clamp(Count, ScribeRepeat.MinInterval, ScribeRepeat.MaxCount);
        if (!ScribeRepeat.TryCreate(Unit, interval, End, End == ScribeRepeatEnd.OnDate ? EndDate : null, count, out rule))
            return false;
        if (!ScribeRepeatPresets.EndsBeforeTask(rule, taskDate, shape)) return true;
        endBeforeTask = true;
        return false;
    }
}

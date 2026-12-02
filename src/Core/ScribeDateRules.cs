namespace Scribe.Core;

/// <summary>Where a dated task stands relative to today.</summary>
public enum ScribeDateStatusKind : byte
{
    /// <summary>The task is checked off.</summary>
    Done = 0,

    /// <summary>Unchecked, and its (clamped) date is today.</summary>
    DueToday = 1,

    /// <summary>Unchecked, and its date is later than today.</summary>
    Upcoming = 2,

    /// <summary>Unchecked, and its date has passed.</summary>
    Overdue = 3,
}

/// <summary>A dated task's status. <see cref="Days"/> is the number of days until the date for
/// <see cref="ScribeDateStatusKind.Upcoming"/>, since it for <see cref="ScribeDateStatusKind.Overdue"/>, and
/// 0 otherwise.</summary>
public readonly record struct ScribeDateStatus(ScribeDateStatusKind Kind, int Days);

/// <summary>
/// The pure rules for dated blocks: status relative to today and the next occurrence of a repeat. Only
/// completable blocks (<see cref="ScribeBlock.IsCompletable"/>) have a status; a dated note or quest
/// objective has none. Every comparison uses the clamped day
/// (<see cref="IScribeCalendarShape.Clamp"/>); stored days are never rewritten here.
/// </summary>
public static class ScribeDateRules
{
    /// <summary>Whether a block of <paramref name="kind"/> can carry a date through the UI: a Task, Tracker, Link or
    /// Craft. Notes and quest objectives never do.</summary>
    public static bool CanCarryDate(ScribeBlockKind kind) =>
        kind is ScribeBlockKind.Task or ScribeBlockKind.Tracker or ScribeBlockKind.Link or ScribeBlockKind.Craft;

    /// <summary>Whether the UI offers dates on <paramref name="block"/>: a Task, Tracker, Link or Craft that did not
    /// come from an assignment. Other kinds keep a date they carry but are never dated through the menu.</summary>
    public static bool IsDatable(ScribeBlock block) =>
        CanCarryDate(block.Kind) && block.Assignment is null;

    /// <summary>Whether <paramref name="block"/> repeats: a Task that did not come from an assignment. A Tracker,
    /// Link or Craft never repeats, whatever flag it stores.</summary>
    public static bool CanRepeat(ScribeBlock block) =>
        block.Kind == ScribeBlockKind.Task && block.Assignment is null;

    /// <summary>Whether <paramref name="block"/> shows a date chip: a Task, Tracker, Link or Craft with a date,
    /// assigned or not. An assigned row shows the due date its assigner sent but is never datable
    /// (<see cref="IsDatable"/>).</summary>
    public static bool ShowsDate(ScribeBlock block) =>
        CanCarryDate(block.Kind) && block.Date is not null;

    /// <summary>Whether a refused date operation is reported to the player: the row exists and cannot take the
    /// operation (a set or clear needs <see cref="IsDatable"/>, a repeat change needs <see cref="CanRepeat"/>) or
    /// its document is read-only. The row-kind check does not depend on whether the change would do anything. A
    /// missing row is never reported.</summary>
    public static bool ShouldReportDateRefusal(ScribeBlock? task, bool documentReadOnly, bool repeatChange = false) =>
        task is not null && ((repeatChange ? !CanRepeat(task) : !IsDatable(task)) || documentReadOnly);

    /// <summary>The due date to send with a staged block: its date when it is a Task, Tracker, Link or Craft with no
    /// assignment, else null. An accepted assigned row sends none, so the original assigner's due date never
    /// reaches a new recipient.</summary>
    public static ScribeDate? DueDateToSend(ScribeBlock block) =>
        IsDatable(block) ? block.Date : null;

    /// <summary>Whether a pin shows a date chip: a live (not orphaned) Task, Tracker, Link or Craft pin with a date,
    /// assigned or not.</summary>
    public static bool PinShowsDate(ScribePinnedRef pin) =>
        CanCarryDate(pin.Kind) && pin.Date is not null && !pin.Orphaned;

    /// <summary>Whether the Pin Tab offers date entries on a pin: a live (not orphaned) Task, Tracker, Link or Craft
    /// pin that is not an accepted assignment, dated or not. The server re-checks the block, so a stale snapshot
    /// changes nothing.</summary>
    public static bool PinCanDate(ScribePinnedRef pin) =>
        CanCarryDate(pin.Kind) && !pin.Orphaned && !pin.IsAcceptedAssignment;

    /// <summary>Whether an Inbox or Sent History row's date chip is drawn as done (date alone, dimmed): the
    /// assignment is in a terminal state. A live assignment (Sent, Unaccepted, Accepted) shows its status.</summary>
    public static bool AssignmentChipIsDone(ScribeAssignmentState state) => state.IsTerminal();

    /// <summary>Whether a surface that stays open across days rebuilds its date chips: the in-game day changed
    /// (forward or backward) since <paramref name="lastDay"/> and a displayed pin is dated.</summary>
    public static bool ShouldRebuildForDayChange(ScribeDate lastDay, ScribeDate currentDay, bool anyDatedDisplayed) =>
        anyDatedDisplayed && lastDay != currentDay;

    /// <summary>The block's status relative to <paramref name="today"/>, or null for an undated or
    /// non-completable block.</summary>
    public static ScribeDateStatus? Classify(ScribeBlock block, ScribeDate today, IScribeCalendarShape shape) =>
        Classify(block.Date, block.Done, block.IsCompletable, today, shape);

    /// <summary>The status of a task described by plain values (a block, or a pin's snapshot), or null when
    /// <paramref name="date"/> is null or the task is not <paramref name="completable"/>.</summary>
    public static ScribeDateStatus? Classify(ScribeDate? date, bool done, bool completable, ScribeDate today,
        IScribeCalendarShape shape)
    {
        if (date is not { } d || !completable) return null;
        if (done) return new ScribeDateStatus(ScribeDateStatusKind.Done, 0);

        int difference = shape.ToOrdinal(d) - shape.ToOrdinal(today);
        if (difference == 0) return new ScribeDateStatus(ScribeDateStatusKind.DueToday, 0);
        return difference > 0
            ? new ScribeDateStatus(ScribeDateStatusKind.Upcoming, difference)
            : new ScribeDateStatus(ScribeDateStatusKind.Overdue, -difference);
    }

    /// <summary>
    /// The next occurrence of a repeating block, or null when the block has no rule, is not a plain Task, or its
    /// series has ended. It is the first occurrence strictly after the stored date and on or after
    /// <paramref name="today"/>, where an occurrence is the stored date stepped forward by the rule's interval:
    /// day steps count from the stored date's clamped day; month and year steps keep the stored day, so a day
    /// clamped in a short month returns to the original day in a longer one. It always steps at least once. An
    /// After N end reduces the remaining count by the steps taken and ends the series below 1; an On a date end
    /// ends it when the candidate is later than the end date (clamped, inclusive); a candidate past
    /// <see cref="ScribeDate.MaxYear"/> ends it. The block's checked state is not consulted.
    /// </summary>
    public static ScribeNextOccurrence? NextOccurrence(ScribeBlock block, ScribeDate today, IScribeCalendarShape shape)
    {
        if (block.Date is not { } date || block.Repeat is not { } rule || !CanRepeat(block)) return null;

        long todayOrdinal = shape.ToOrdinal(today);
        long storedOrdinal = shape.ToOrdinal(date);
        long lastOrdinal = shape.ToOrdinal(ScribeDate.Create(ScribeDate.MaxYear, ScribeDate.MonthsPerYear,
            shape.DaysInMonth(ScribeDate.MaxYear, ScribeDate.MonthsPerYear)));

        ScribeDate candidate;
        long steps;
        if (rule.Unit == ScribeRepeatUnit.Day)
        {
            steps = Math.Max(1, CeilDiv(todayOrdinal - storedOrdinal, rule.Interval));
            long candidateOrdinal = storedOrdinal + steps * rule.Interval;
            if (candidateOrdinal > lastOrdinal) return null;
            candidate = shape.FromOrdinal(candidateOrdinal);
        }
        else
        {
            long monthsPerStep = rule.Unit == ScribeRepeatUnit.Year
                ? (long)rule.Interval * ScribeDate.MonthsPerYear
                : rule.Interval;
            long storedMonth = (long)(date.Year - 1) * ScribeDate.MonthsPerYear + (date.Month - 1);
            long todayMonth = (long)(today.Year - 1) * ScribeDate.MonthsPerYear + (today.Month - 1);
            steps = Math.Max(1, CeilDiv(todayMonth - storedMonth, monthsPerStep));
            while (true)
            {
                long monthIndex = storedMonth + steps * monthsPerStep;
                long year = monthIndex / ScribeDate.MonthsPerYear + 1;
                if (year > ScribeDate.MaxYear) return null;
                candidate = ScribeDate.Create((int)year, (int)(monthIndex % ScribeDate.MonthsPerYear) + 1, date.Day);
                if (shape.ToOrdinal(candidate) >= todayOrdinal) break;
                steps++;
            }
        }

        int remaining = 0;
        switch (rule.End)
        {
            case ScribeRepeatEnd.AfterCount:
                if (rule.Remaining - steps < 1) return null;
                remaining = (int)(rule.Remaining - steps);
                break;
            case ScribeRepeatEnd.OnDate:
                if (shape.ToOrdinal(candidate) > shape.ToOrdinal(rule.EndDate!.Value)) return null;
                break;
        }
        return new ScribeNextOccurrence(candidate, remaining);
    }

    /// <summary>Division rounding toward positive infinity, for a positive <paramref name="divisor"/>.</summary>
    private static long CeilDiv(long value, long divisor) =>
        value >= 0 ? (value + divisor - 1) / divisor : -(-value / divisor);

    /// <summary>The hour of the world's day a reminder starts at: midnight 0, dawn a quarter, noon a half and
    /// dusk three quarters of <paramref name="hoursPerDay"/>. Fixed fractions, not real daylight.</summary>
    public static double ReminderHour(ScribeReminderTime time, double hoursPerDay) => time switch
    {
        ScribeReminderTime.Midnight => 0,
        ScribeReminderTime.Dawn => hoursPerDay * 0.25,
        ScribeReminderTime.Noon => hoursPerDay * 0.5,
        ScribeReminderTime.Dusk => hoursPerDay * 0.75,
        _ => hoursPerDay * 0.25,
    };

    /// <summary>
    /// Whether a pin is reminding: it has a date, is an unchecked live Task, Tracker, Link or Craft, and the current time is at or
    /// after its reminder moment (the clamped date minus Remind days ahead, at the Reminder time of that day).
    /// Day numbers are compared directly, so a moment before the world's first day is simply already past.
    /// Ignores <see cref="ScribePinnedRef.RemindedDate"/>.
    /// </summary>
    public static bool IsReminding(ScribeReminderInput input, ScribeDate today, double hourOfDay, double hoursPerDay,
        ScribePlayerSettings settings, IScribeCalendarShape shape)
    {
        if (input.Date is not { } date || input.Done || input.Orphaned || !input.Completable) return false;

        int momentDay = shape.ToOrdinal(date) - ScribePlayerSettings.NormalizeRemindDaysAhead(settings.RemindDaysAhead);
        int todayDay = shape.ToOrdinal(today);
        if (todayDay != momentDay) return todayDay > momentDay;
        return hourOfDay >= ReminderHour(ScribePlayerSettings.NormalizeReminderTime(settings.ReminderTime), hoursPerDay);
    }

    /// <summary>Whether a reminding pin still has to remind: it has not recorded <paramref name="date"/>. Compares
    /// the stored dates, not clamped ones, so a days-per-month change cannot alter the answer.</summary>
    public static bool ShouldFireReminder(bool reminding, ScribeDate date, ScribeDate? remindedDate) =>
        reminding && remindedDate != date;
}

/// <summary>What <see cref="ScribeDateRules.IsReminding"/> needs from a pin: its date, done state, whether it
/// is a completable Task, and whether it is orphaned.</summary>
public readonly record struct ScribeReminderInput(ScribeDate? Date, bool Done, bool Completable, bool Orphaned)
{
    /// <summary>The input for a pin snapshot; completable exactly when the pinned block is a Task.</summary>
    public static ScribeReminderInput For(ScribePinnedRef pin) =>
        new(pin.Date, pin.LastKnownDone, ScribeDateRules.CanCarryDate(pin.Kind), pin.Orphaned);
}

/// <summary>The next occurrence of a repeating task: its date and the occurrences left for an After N end
/// (0 for other ends).</summary>
public readonly record struct ScribeNextOccurrence(ScribeDate Date, int Remaining);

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
/// The pure rules for dated blocks: status relative to today and the yearly repeat rollover. Only
/// completable blocks (<see cref="ScribeBlock.IsCompletable"/>) have a status or roll over; a dated note or
/// quest objective has neither. Every comparison uses the clamped day
/// (<see cref="IScribeCalendarShape.Clamp"/>); stored days are never rewritten here.
/// </summary>
public static class ScribeDateRules
{
    /// <summary>Whether a block of <paramref name="kind"/> can carry a date through the UI: a Task, Tracker or
    /// Link. Notes, crafts and quest objectives never do.</summary>
    public static bool CanCarryDate(ScribeBlockKind kind) =>
        kind is ScribeBlockKind.Task or ScribeBlockKind.Tracker or ScribeBlockKind.Link;

    /// <summary>Whether the UI offers dates on <paramref name="block"/>: a Task, Tracker or Link that did not
    /// come from an assignment. Other kinds keep a date they carry but are never dated through the menu.</summary>
    public static bool IsDatable(ScribeBlock block) =>
        CanCarryDate(block.Kind) && block.Assignment is null;

    /// <summary>Whether <paramref name="block"/> repeats: a Task that did not come from an assignment. A Tracker
    /// or Link never repeats, whatever flag it stores.</summary>
    public static bool CanRepeat(ScribeBlock block) =>
        block.Kind == ScribeBlockKind.Task && block.Assignment is null;

    /// <summary>Whether <paramref name="block"/> shows a date chip: a Task, Tracker or Link with a date,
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

    /// <summary>The due date to send with a staged block: its date when it is a Task, Tracker or Link with no
    /// assignment, else null. An accepted assigned row sends none, so the original assigner's due date never
    /// reaches a new recipient.</summary>
    public static ScribeDate? DueDateToSend(ScribeBlock block) =>
        IsDatable(block) ? block.Date : null;

    /// <summary>Whether a pin shows a date chip: a live (not orphaned) Task, Tracker or Link pin with a date,
    /// assigned or not.</summary>
    public static bool PinShowsDate(ScribePinnedRef pin) =>
        CanCarryDate(pin.Kind) && pin.Date is not null && !pin.Orphaned;

    /// <summary>Whether the Pin Tab offers date entries on a pin: a live (not orphaned) Task, Tracker or Link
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
    /// The date a repeating block rolls over to, or null when it does not roll over now. A block rolls over
    /// when it is completable, checked, repeats yearly, and its clamped date is before today. The new date
    /// keeps the stored month and day, in the earliest year whose clamped date is on or after today, so a
    /// rollover first evaluated on an anniversary lands on today. The caller sets the new date and unchecks
    /// the block. An unchecked past date never rolls over (it stays overdue), and a checked date that is
    /// today or later waits until it has passed.
    /// </summary>
    public static ScribeDate? NextOccurrence(ScribeBlock block, ScribeDate today, IScribeCalendarShape shape)
    {
        if (block.Date is not { } date || !CanRepeat(block) || !block.RepeatYearly || !block.Done) return null;

        int todayOrdinal = shape.ToOrdinal(today);
        if (shape.ToOrdinal(date) >= todayOrdinal) return null;

        for (int year = Math.Max(date.Year + 1, today.Year); year <= ScribeDate.MaxYear; year++)
        {
            var candidate = ScribeDate.Create(year, date.Month, date.Day);
            if (shape.ToOrdinal(candidate) >= todayOrdinal) return candidate;
        }
        return null;
    }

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
    /// Whether a pin is reminding: it has a date, is an unchecked live Task, Tracker or Link, and the current time is at or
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

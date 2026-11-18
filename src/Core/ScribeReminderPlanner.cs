namespace Scribe.Core;

/// <summary>Identifies one reminder: a pinned task and the date it is due.</summary>
public readonly record struct ScribeReminderKey(Guid DocId, Guid TaskId, ScribeDate Date);

/// <summary>One pin as the planner sees it this tick. <see cref="Reminding"/> comes from
/// <see cref="ScribeDateRules.IsReminding"/>.</summary>
public readonly record struct ScribeReminderPin(
    Guid DocId, Guid TaskId, ScribeDate? Date, bool Done, bool Reminding, ScribeDate? RemindedDate);

/// <summary>What the planner remembers about a pin from the previous tick.</summary>
public readonly record struct ScribeReminderPrevious(bool Reminding, bool Done, int SettingsStamp);

/// <summary>Which chat line a plan calls for.</summary>
public enum ScribeReminderLine
{
    None = 0,
    /// <summary>One task came due: names it (<see cref="ScribeReminderPlan.Announce"/> holds its key).</summary>
    Single = 1,
    /// <summary>Several tasks came due in one evaluation: a count.</summary>
    Count = 2,
    /// <summary>Tasks that came due while the player was away: a count.</summary>
    Away = 3,
}

/// <summary>The planner's decisions for one tick.</summary>
public sealed record ScribeReminderPlan(
    IReadOnlyList<ScribeReminderKey> Record,
    IReadOnlyList<ScribeReminderKey> Announce,
    ScribeReminderLine Line,
    int Count,
    IReadOnlyDictionary<ScribeReminderKey, ScribeReminderPrevious> Next);

/// <summary>
/// The pure decision table behind the client's reminder ticker: which reminders to record on the server, which
/// to announce in chat, and what to remember for the next tick. Pins that are reminding and have not recorded
/// their date are recorded, and announced only when they started reminding because time passed (never because
/// they were just pinned, dated, unchecked, or a reminder setting changed). The first evaluation of a session
/// reports everything outstanding as one "while you were away" line. A key already in
/// <c>sentKeys</c> is never recorded or announced again in the session.
/// </summary>
public static class ScribeReminderPlanner
{
    public static ScribeReminderPlan Plan(
        IReadOnlyList<ScribeReminderPin> current,
        IReadOnlyDictionary<ScribeReminderKey, ScribeReminderPrevious> previous,
        HashSet<ScribeReminderKey> sentKeys,
        bool isFirstEvaluation,
        int settingsStamp,
        bool chatOn)
    {
        var record = new List<ScribeReminderKey>();
        var announce = new List<ScribeReminderKey>();
        var next = new Dictionary<ScribeReminderKey, ScribeReminderPrevious>();
        var live = new HashSet<ScribeReminderKey>();

        foreach (var pin in current)
        {
            if (pin.Date is not { } date) continue;
            var key = new ScribeReminderKey(pin.DocId, pin.TaskId, date);
            live.Add(key);
            next[key] = new ScribeReminderPrevious(pin.Reminding, pin.Done, settingsStamp);

            if (!ScribeDateRules.ShouldFireReminder(pin.Reminding, date, pin.RemindedDate)) continue;
            if (sentKeys.Contains(key)) continue;

            record.Add(key);
            bool silent = isFirstEvaluation
                || !previous.TryGetValue(key, out var before)
                || before.Done != pin.Done
                || before.SettingsStamp != settingsStamp
                || before.Reminding;
            if (!silent) announce.Add(key);
        }

        foreach (var key in record) sentKeys.Add(key);
        sentKeys.RemoveWhere(k => !live.Contains(k));

        if (!chatOn)
            return new ScribeReminderPlan(record, Array.Empty<ScribeReminderKey>(), ScribeReminderLine.None, 0, next);
        if (isFirstEvaluation)
            return new ScribeReminderPlan(record, Array.Empty<ScribeReminderKey>(),
                record.Count > 0 ? ScribeReminderLine.Away : ScribeReminderLine.None, record.Count, next);
        var line = announce.Count == 0 ? ScribeReminderLine.None
            : announce.Count == 1 ? ScribeReminderLine.Single : ScribeReminderLine.Count;
        return new ScribeReminderPlan(record, announce, line, announce.Count, next);
    }
}

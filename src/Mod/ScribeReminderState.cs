using System;
using System.Collections.Generic;

namespace Scribe;

/// <summary>The client-side set of pins that are currently reminding, filled by the reminder ticker once a
/// second and read by the HUD and the Pin Tab to colour a chip. Keyed by (document, task).</summary>
internal sealed class ScribeReminderState
{
    private HashSet<(Guid DocId, Guid TaskId)> reminding = new();

    public bool IsReminding(Guid docId, Guid taskId) => reminding.Contains((docId, taskId));

    /// <summary>Replaces the set; returns true when it changed.</summary>
    public bool Replace(HashSet<(Guid DocId, Guid TaskId)> next)
    {
        if (reminding.SetEquals(next)) return false;
        reminding = next;
        return true;
    }
}

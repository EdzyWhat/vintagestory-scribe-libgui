using ProtoBuf;
using Scribe.Core;

namespace Scribe;

/// <summary>What a <see cref="ScribeSetTaskDateMessage"/> asks the server to do to one task's date.</summary>
public enum ScribeDateOperation : byte
{
    /// <summary>Set the date from <c>Year</c>, <c>Month</c> and <c>Day</c>; the task's repeat rule is kept.</summary>
    SetDate = 0,

    /// <summary>Remove the date and the repeat rule.</summary>
    ClearDate = 1,

    /// <summary>Set or clear the repeat rule; ignored on an undated task.</summary>
    SetRepeat = 2,
}

/// <summary>
/// Client -&gt; server: change one task's date from a read view, addressed by stable identity
/// <c>(DocId, TaskId)</c>. One operation per message, not the whole date state, so a client with a stale view
/// cannot overwrite another viewer's change. The server refuses while another player holds the document's editor
/// lock, and for a document, task or date it cannot apply; every refusal re-sends the authoritative document to
/// the sender so the read view's optimistic copy reverts.
/// </summary>
[ProtoContract]
public sealed class ScribeSetTaskDateMessage
{
    /// <summary>The owning document's <c>DocId</c> as 16 raw bytes.</summary>
    [ProtoMember(1)]
    public byte[]? DocId { get; set; }

    /// <summary>The task's <c>TaskId</c> as 16 raw bytes.</summary>
    [ProtoMember(2)]
    public byte[]? TaskId { get; set; }

    /// <summary>The <see cref="ScribeDateOperation"/> as its raw byte; an unknown value is ignored.</summary>
    [ProtoMember(3)]
    public byte Operation { get; set; }

    /// <summary>The date's year for <see cref="ScribeDateOperation.SetDate"/>.</summary>
    [ProtoMember(4)]
    public int Year { get; set; }

    /// <summary>The date's month (1..12) for <see cref="ScribeDateOperation.SetDate"/>.</summary>
    [ProtoMember(5)]
    public int Month { get; set; }

    /// <summary>The date's day for <see cref="ScribeDateOperation.SetDate"/>.</summary>
    [ProtoMember(6)]
    public int Day { get; set; }

    /// <summary>The flag older senders use for <see cref="ScribeDateOperation.SetRepeat"/>: with
    /// <see cref="HasRule"/> false, true sets Yearly and false clears the rule.</summary>
    [ProtoMember(7)]
    public bool Repeat { get; set; }

    /// <summary>True when the rule members below carry the repeat; false for an older sender, whose
    /// <see cref="Repeat"/> bool alone decides.</summary>
    [ProtoMember(8)]
    public bool HasRule { get; set; }

    /// <summary>The rule's <see cref="Scribe.Core.ScribeRepeatUnit"/> as its raw byte.</summary>
    [ProtoMember(9)]
    public byte RuleUnit { get; set; }

    /// <summary>The rule's interval (1 to 999). With <see cref="HasRule"/> true, 0 means no rule.</summary>
    [ProtoMember(10)]
    public int RuleInterval { get; set; }

    /// <summary>The rule's <see cref="Scribe.Core.ScribeRepeatEnd"/> as its raw byte.</summary>
    [ProtoMember(11)]
    public byte RuleEnd { get; set; }

    /// <summary>The end date's year, month and day for an On a date end.</summary>
    [ProtoMember(12)]
    public int EndYear { get; set; }

    [ProtoMember(13)]
    public int EndMonth { get; set; }

    [ProtoMember(14)]
    public int EndDay { get; set; }

    /// <summary>The occurrences remaining for an After N end.</summary>
    [ProtoMember(15)]
    public int RuleRemaining { get; set; }

    /// <summary>The message for a repeat change: <paramref name="rule"/> or none (null).</summary>
    public static ScribeSetTaskDateMessage ForRepeat(byte[] docId, byte[] taskId, ScribeRepeat? rule)
    {
        var message = new ScribeSetTaskDateMessage
        {
            DocId = docId,
            TaskId = taskId,
            Operation = (byte)ScribeDateOperation.SetRepeat,
            Repeat = rule == ScribeRepeat.Yearly,
            HasRule = true,
        };
        if (rule is not { } r) return message;
        message.RuleUnit = (byte)r.Unit;
        message.RuleInterval = r.Interval;
        message.RuleEnd = (byte)r.End;
        message.RuleRemaining = r.Remaining;
        if (r.EndDate is { } end)
        {
            message.EndYear = end.Year;
            message.EndMonth = end.Month;
            message.EndDay = end.Day;
        }
        return message;
    }

    /// <summary>The rule this message carries. <paramref name="valid"/> is false when the members do not form a
    /// rule (unknown unit or end, interval outside 1 to 999, a count below 1, a bad end date); a message with
    /// no rule is valid and yields null.</summary>
    public ScribeRepeat? ReadRule(out bool valid)
    {
        valid = true;
        if (!HasRule) return Repeat ? ScribeRepeat.Yearly : null;
        if (RuleInterval == 0) return null;
        ScribeDate? endDate = null;
        if ((ScribeRepeatEnd)RuleEnd == ScribeRepeatEnd.OnDate)
        {
            if (!ScribeDate.TryCreate(EndYear, EndMonth, EndDay, out var parsed))
            {
                valid = false;
                return null;
            }
            endDate = parsed;
        }
        if (ScribeRepeat.TryCreate((ScribeRepeatUnit)RuleUnit, RuleInterval, (ScribeRepeatEnd)RuleEnd, endDate,
                RuleRemaining, out var rule))
            return rule;
        valid = false;
        return null;
    }
}

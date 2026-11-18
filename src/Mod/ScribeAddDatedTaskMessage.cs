using ProtoBuf;

namespace Scribe;

/// <summary>
/// Client -&gt; server: add one plain Task dated <c>(Year, Month, Day)</c> to a document from a read view that has
/// no editor (the Calendar's day click). The server refuses while another player holds the document's editor
/// lock, in a read-only document, for blank text or an invalid date; every refusal re-sends the authoritative
/// document to the sender so the read view's optimistic copy reverts.
/// </summary>
[ProtoContract]
public sealed class ScribeAddDatedTaskMessage
{
    /// <summary>The owning document's <c>DocId</c> as 16 raw bytes.</summary>
    [ProtoMember(1)]
    public byte[]? DocId { get; set; }

    /// <summary>The task text; trimmed and clipped by the server.</summary>
    [ProtoMember(2)]
    public string? Text { get; set; }

    [ProtoMember(3)]
    public int Year { get; set; }

    [ProtoMember(4)]
    public int Month { get; set; }

    [ProtoMember(5)]
    public int Day { get; set; }

    /// <summary>The <see cref="ScribeNewTaskInsert"/> position as its raw value; an unknown value falls back to the default.</summary>
    [ProtoMember(6)]
    public int Insert { get; set; }
}

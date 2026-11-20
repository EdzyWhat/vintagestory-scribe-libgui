using ProtoBuf;

namespace Scribe;

/// <summary>
/// Client -&gt; server: add the Tracker, Link or Craft (a Craft parent with its ingredient rows) the player just picked
/// in the Handbook to a document dated <c>(Year, Month, Day)</c>, from a read view that has no editor (the Calendar's
/// remembered day). The client builds the blocks, because only it can resolve a Craft recipe, and sends them as a
/// <see cref="Scribe.Core.ScribeDocumentCodec"/> document. The server refuses while another player holds the
/// document's editor lock, in a read-only document, for an invalid date or for blocks it does not accept; every
/// refusal re-sends the authoritative document to the sender so the read view's optimistic copy reverts.
/// </summary>
[ProtoContract]
public sealed class ScribeAddDatedBlocksMessage
{
    /// <summary>The owning document's <c>DocId</c> as 16 raw bytes.</summary>
    [ProtoMember(1)]
    public byte[]? DocId { get; set; }

    /// <summary>The blocks to add, as a serialized document that holds only them.</summary>
    [ProtoMember(2)]
    public byte[]? Blocks { get; set; }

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

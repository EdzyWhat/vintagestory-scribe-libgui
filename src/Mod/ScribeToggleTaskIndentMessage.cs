using ProtoBuf;

namespace Scribe;

/// <summary>
/// Client -&gt; server: flip a task row between depth 0 and depth 1 in a document, addressed by stable identity
/// (<see cref="DocId"/>/<see cref="TaskId"/> are raw 16-byte <c>Guid</c>s). The server flips the depth the row has
/// when the message arrives, refuses while another player holds the editor lock, and answers with the
/// authoritative document.
/// </summary>
[ProtoContract]
public sealed class ScribeToggleTaskIndentMessage
{
    /// <summary>The owning document's <c>DocId</c> as 16 raw bytes.</summary>
    [ProtoMember(1)]
    public byte[]? DocId { get; set; }

    /// <summary>The task's <c>TaskId</c> as 16 raw bytes.</summary>
    [ProtoMember(2)]
    public byte[]? TaskId { get; set; }
}

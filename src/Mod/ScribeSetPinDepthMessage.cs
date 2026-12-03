using ProtoBuf;

namespace Scribe;

/// <summary>
/// Client -&gt; server: set the depth of the sending player's own pin on a task, addressed by the task's stable
/// identity. <see cref="DocId"/>/<see cref="TaskId"/> are raw 16-byte <c>Guid</c>s, like
/// <see cref="ScribeSetPinMessage"/>. Only the player's pin changes; the source document is never touched.
/// </summary>
[ProtoContract]
public sealed class ScribeSetPinDepthMessage
{
    /// <summary>The owning document's <c>DocId</c> as 16 raw bytes.</summary>
    [ProtoMember(1)]
    public byte[]? DocId { get; set; }

    /// <summary>The task's <c>TaskId</c> as 16 raw bytes.</summary>
    [ProtoMember(2)]
    public byte[]? TaskId { get; set; }

    /// <summary>The pin's new depth; clamped to 0 or 1 on the server.</summary>
    [ProtoMember(3)]
    public int Depth { get; set; }
}

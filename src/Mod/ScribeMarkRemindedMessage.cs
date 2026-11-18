using System.Collections.Generic;
using ProtoBuf;

namespace Scribe;

/// <summary>
/// Client -&gt; server: the sending player's pins that reminded in one evaluation. The entries are PARALLEL
/// lists: <see cref="DocIds"/>[i], <see cref="TaskIds"/>[i] (raw 16-byte <c>Guid</c>s) and the date
/// <see cref="Years"/>[i]/<see cref="Months"/>[i]/<see cref="Days"/>[i] the pin reminded for.
///
/// The server stores each date on the sender's own pin only (<see cref="ScribePinStore.MarkReminded"/>),
/// ignoring an unknown pin, an invalid date or a date the pin no longer has, then re-sends the sender's pins
/// once for the whole message.
/// </summary>
[ProtoContract]
public sealed class ScribeMarkRemindedMessage
{
    [ProtoMember(1)]
    public List<byte[]>? DocIds { get; set; }

    [ProtoMember(2)]
    public List<byte[]>? TaskIds { get; set; }

    [ProtoMember(3)]
    public List<int>? Years { get; set; }

    [ProtoMember(4)]
    public List<int>? Months { get; set; }

    [ProtoMember(5)]
    public List<int>? Days { get; set; }
}

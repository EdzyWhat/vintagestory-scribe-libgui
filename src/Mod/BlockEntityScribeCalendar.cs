using Scribe.Core;
using Vintagestory.API.Client;

namespace Scribe;

/// <summary>
/// The Calendar's placed-block entity: the Chalkboard's wall mounting, page art and layout with its own
/// default title, mesh cache key and document policy (no block or pin cap; a completion under the Delete
/// policy behaves as Sink, so completing never removes a task).
/// </summary>
public sealed class BlockEntityScribeCalendar : BlockEntityScribeChalkboard
{
    protected override string DefaultDocumentTitleKey => "scribe:doctitle-calendar";

    protected override string MeshCacheKeyPrefix => "scribecalendarmesh";

    /// <summary>No live box tuning: the Calendar keeps its block type's selection box.</summary>
    protected override ScribeBoxTuningTarget? TuningTarget => null;

    protected override ScribeDocumentPolicy HostPolicy => ScribeDocumentPolicy.Unlimited with { DeleteBecomesSink = true };

    protected override ScribeDialogBase CreateDialog(ICoreClientAPI capi) =>
        new GuiDialogScribeCalendar(Pos, this, capi);
}

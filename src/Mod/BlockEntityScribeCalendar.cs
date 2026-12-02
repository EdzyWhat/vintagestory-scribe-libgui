using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

namespace Scribe;

/// <summary>
/// The Calendar's placed-block entity: the Chalkboard's wall mounting with its own page art and its own layout proportions,
/// its own default title, mesh cache key and document policy (no block or pin cap; a completion under the Delete
/// policy behaves as Sink, so completing never removes a task).
/// </summary>
public sealed class BlockEntityScribeCalendar : BlockEntityScribeChalkboard
{
    protected override ScribeBackdropSpec PageBackdrop => ScribeBackdrops.CalendarPage;

    /// <summary>The Calendar page art is 192x145, 1.5 times the Lectern's width at the same height.</summary>
    protected override float PageAspect => 145f / 192f;

    protected override float PageWidthScale => 1.5f;

    protected override ScribeLayoutProportions? LayoutProportions => ScribeLayoutProportions.Default with
    {
        InnerHFrac = 0.822f,
        SideColFrac = 0.06f,
        RightColFrac = 0.044f,
        TitleBtnsWFrac = 0.88f,
        TitlePadRightFrac = 0.02f,
    };

    protected override string DefaultDocumentTitleKey => "scribe:doctitle-calendar";

    protected override string MeshCacheKeyPrefix => "scribecalendarmesh";

    /// <summary>No live box tuning: the Calendar keeps its block type's selection box.</summary>
    protected override ScribeBoxTuningTarget? TuningTarget => null;

    protected override ScribeDocumentPolicy HostPolicy => ScribeDocumentPolicy.Unlimited;

    /// <summary>The client's renderer for the drawn face; null on the server and when the block type has no
    /// <c>faceArea</c>.</summary>
    private ScribeCalendarFaceRenderer? faceRenderer;

    public override void Initialize(ICoreAPI api)
    {
        base.Initialize(api);
        if (api is not ICoreClientAPI capi) return;

        DisposeFace();
        var area = ReadFaceArea(Block?.Attributes?["faceArea"]);
        var faces = ModSystem?.CalendarFaces;
        if (area is not null && faces is not null) faceRenderer = new ScribeCalendarFaceRenderer(capi, faces, this, area.Value);
    }

    public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
    {
        base.FromTreeAttributes(tree, worldForResolving);
        faceRenderer?.MarkStale();
    }

    public override void OnBlockRemoved()
    {
        DisposeFace();
        base.OnBlockRemoved();
    }

    public override void OnBlockUnloaded()
    {
        DisposeFace();
        base.OnBlockUnloaded();
    }

    private void DisposeFace()
    {
        faceRenderer?.Dispose();
        faceRenderer = null;
    }

    private static ScribeFaceArea? ReadFaceArea(JsonObject? json)
    {
        if (json is null || !json.Exists) return null;
        float? Read(string key) => json[key].Exists ? json[key].AsFloat() : null;
        return ScribeFaceArea.TryCreate(Read("x"), Read("y"), Read("width"), Read("height"), Read("depth"));
    }

    protected override ScribeDialogBase CreateDialog(ICoreClientAPI capi) =>
        new GuiDialogScribeCalendar(Pos, this, capi);
}

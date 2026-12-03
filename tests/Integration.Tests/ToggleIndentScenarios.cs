using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;

namespace Integration.Tests;

/// <summary>
/// The row menu's Toggle indent against a real server: the document flip applied by identity behind the editor
/// lock, and a pin's depth that belongs to the pin rather than to its source row.
/// </summary>
public class ToggleIndentScenarios : AtlasScenarioBase
{
    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    /// <summary>Places a lectern holding A (depth 0), B (0) with subtasks B1 and B2 (1), and C (0), written by
    /// <paramref name="editor"/>, who then holds the editor lock.</summary>
    private async Task<(BlockEntityScribeLectern lectern, Guid docId)> SeedLectern(
        ITestPlayer editor, Vintagestory.API.MathTools.BlockPos pos)
    {
        World.SetBlock("scribe:scribelectern", pos);
        await World.Ticks(2);
        var lectern = World.BlockEntityAt<BlockEntityScribeLectern>(pos);
        Assert.NotNull(lectern);

        lectern!.OnRightClick(editor.Player, wantEditor: true, quickAdd: false);
        var doc = new ScribeDocument();
        doc.ReplaceBlocks(new[]
        {
            new ScribeBlock(ScribeBlockKind.Task, "A"),
            new ScribeBlock(ScribeBlockKind.Task, "B"),
            new ScribeBlock(ScribeBlockKind.Task, "B1", depth: 1),
            new ScribeBlock(ScribeBlockKind.Task, "B2", depth: 1),
            new ScribeBlock(ScribeBlockKind.Task, "C"),
        });
        Assert.True(lectern.ApplyEdit(editor.Player, ScribeDocumentCodec.Serialize(doc)));
        return (lectern, lectern.Document.DocId);
    }

    private static int[] Depths(BlockEntityScribeLectern lectern) => lectern.Document.Blocks.Select(b => b.Depth).ToArray();

    private static Guid IdOf(BlockEntityScribeLectern lectern, string text) =>
        lectern.Document.Blocks.First(b => b.Text == text).TaskId;

    [AtlasScenario(RollbackWorld = true)]
    public async Task Toggle_FlipsTheRowByIdentity_AndFlipsBack()
    {
        var player = await World.JoinPlayer("IndentFlip");
        var (lectern, docId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        var a = IdOf(lectern, "A");

        Mod.ToggleTaskIndentForPlayer(player.Player, docId, a);
        Assert.Equal(new[] { 1, 0, 1, 1, 0 }, Depths(lectern));

        Mod.ToggleTaskIndentForPlayer(player.Player, docId, a);
        Assert.Equal(new[] { 0, 0, 1, 1, 0 }, Depths(lectern));
        Assert.Equal(new[] { "A", "B", "B1", "B2", "C" }, lectern.Document.Blocks.Select(b => b.Text).ToArray());
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Toggle_OnAParent_LeavesItsRunFlatAtDepthOne()
    {
        var player = await World.JoinPlayer("IndentParent");
        var (lectern, docId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));

        Mod.ToggleTaskIndentForPlayer(player.Player, docId, IdOf(lectern, "B"));

        Assert.Equal(new[] { 0, 1, 1, 1, 0 }, Depths(lectern));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Toggle_OnAMiddleSubtask_KeepsItsPlaceAndAdoptsTheRowsBelow()
    {
        var player = await World.JoinPlayer("IndentMid");
        var (lectern, _) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        // Give B a third subtask so B2 is in the middle of the run.
        var withThird = new ScribeDocument();
        withThird.ReplaceBlocks(new[]
        {
            new ScribeBlock(ScribeBlockKind.Task, "B"),
            new ScribeBlock(ScribeBlockKind.Task, "B1", depth: 1),
            new ScribeBlock(ScribeBlockKind.Task, "B2", depth: 1),
            new ScribeBlock(ScribeBlockKind.Task, "B3", depth: 1),
        });
        Assert.True(lectern.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(withThird)));

        Mod.ToggleTaskIndentForPlayer(player.Player, lectern.Document.DocId, IdOf(lectern, "B2"));

        Assert.Equal(new[] { "B", "B1", "B2", "B3" }, lectern.Document.Blocks.Select(b => b.Text).ToArray());
        Assert.Equal(new[] { 0, 1, 0, 1 }, Depths(lectern));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Toggle_IsRefused_WhileAnotherPlayerHoldsTheEditorLock()
    {
        var holder = await World.JoinPlayer("IndentHolder");
        var other = await World.JoinPlayer("IndentOther");
        var (lectern, docId) = await SeedLectern(holder, World.Spawn.Offset(5, 0, 0));

        Mod.ToggleTaskIndentForPlayer(other.Player, docId, IdOf(lectern, "A"));

        Assert.Equal(new[] { 0, 0, 1, 1, 0 }, Depths(lectern));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task PinDepth_IsThePinsOwn_SourceFlipsDoNotMoveIt_AndPinDepthLeavesTheSource()
    {
        var player = await World.JoinPlayer("IndentPin");
        var (lectern, docId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        var b1 = IdOf(lectern, "B1");
        var uid = player.Player.PlayerUID;

        // A new pin copies the source row's depth.
        Mod.SetPinForPlayer(player.Player, docId, b1, pinned: true);
        Assert.Equal(1, Mod.PinStore!.Get(uid).Single().Depth);

        // Changing the pin's depth leaves the source row alone.
        Mod.SetPinDepthForPlayer(player.Player, docId, b1, 0);
        Assert.Equal(0, Mod.PinStore!.Get(uid).Single().Depth);
        Assert.Equal(new[] { 0, 0, 1, 1, 0 }, Depths(lectern));

        // A later source depth change no longer moves the pin, even after the pin is reconciled with the document.
        Mod.ToggleTaskIndentForPlayer(player.Player, docId, b1);
        Mod.ReconcilePinsAfterEdit(uid, docId, lectern.Document);
        Assert.Equal(0, lectern.Document.FindByTaskId(b1)!.Depth);
        Assert.Equal(0, Mod.PinStore!.Get(uid).Single().Depth);

        // The depth is clamped and survives a save and reload of the pin store.
        Mod.SetPinDepthForPlayer(player.Player, docId, b1, 7);
        Assert.Equal(1, Mod.PinStore!.Get(uid).Single().Depth);
        Assert.True(ScribePinCodec.TryDeserializeStore(Mod.PinStore!.SerializePins(), out var reloaded));
        Assert.Equal(1, reloaded![uid].Single().Depth);
    }
}

using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;
using Vintagestory.API.MathTools;

namespace Integration.Tests;

/// <summary>
/// The Calendar block through the real server completion path: a completion under the Delete policy behaves as
/// Sink (the task stays, checked and moved below the unchecked tasks) while every other host still deletes,
/// and a task can still be deleted by hand.
/// </summary>
public class CalendarScenarios : AtlasScenarioBase
{
    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    /// <summary>Places a Calendar or Chalkboard holding two tasks (A, then B), written by <paramref name="editor"/>.</summary>
    private async Task<(BlockEntityScribeWritingStation station, Guid docId, Guid a, Guid b)> Seed<T>(
        ITestPlayer editor, BlockPos pos, string blockCode) where T : BlockEntityScribeWritingStation
    {
        World.SetBlock(blockCode, pos);
        await World.Ticks(2);
        var station = World.BlockEntityAt<T>(pos);
        Assert.NotNull(station);

        station!.OnRightClick(editor.Player, wantEditor: true, quickAdd: false);
        var doc = new ScribeDocument();
        doc.AddTask("A");
        doc.AddTask("B");
        Assert.True(station.ApplyEdit(editor.Player, ScribeDocumentCodec.Serialize(doc)));
        return (station, station.Document.DocId, station.Document.Blocks[0].TaskId, station.Document.Blocks[1].TaskId);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Pinned_completion_under_delete_policy_keeps_the_calendar_task_sunk()
    {
        var player = await World.JoinPlayer("CalPinned");
        var (cal, docId, a, b) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.SetPinForPlayer(player.Player, docId, a, pinned: true);
        Mod.CompleteTaskForPlayer(player.Player, docId, a, ScribeCompletionPolicy.Delete);

        Assert.NotNull(cal.Document.FindByTaskId(a));
        Assert.True(cal.Document.FindByTaskId(a)!.Done);
        Assert.Equal(new[] { b, a }, cal.Document.Blocks.Select(x => x.TaskId));   // sunk below the unchecked task
        Assert.True(Mod.PinStore!.IsPinned(player.Player.PlayerUID, docId, a));    // Sink keeps the pin
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Unpinned_completion_under_delete_policy_keeps_the_calendar_task_sunk()
    {
        var player = await World.JoinPlayer("CalUnpinned");
        var (cal, docId, a, b) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.CompleteTaskForPlayer(player.Player, docId, a, ScribeCompletionPolicy.Delete);

        Assert.True(cal.Document.FindByTaskId(a)!.Done);
        Assert.Equal(new[] { b, a }, cal.Document.Blocks.Select(x => x.TaskId));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Other_policies_are_unchanged_on_a_calendar()
    {
        var player = await World.JoinPlayer("CalUnpinPol");
        var (cal, docId, a, _) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.SetPinForPlayer(player.Player, docId, a, pinned: true);
        Mod.CompleteTaskForPlayer(player.Player, docId, a, ScribeCompletionPolicy.Unpin);

        Assert.True(cal.Document.FindByTaskId(a)!.Done);
        Assert.False(Mod.PinStore!.IsPinned(player.Player.PlayerUID, docId, a));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task A_calendar_task_can_still_be_deleted_by_hand()
    {
        var player = await World.JoinPlayer("CalHandDel");
        var (cal, _, a, b) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        var doc = new ScribeDocument();
        doc.ReplaceBlocks(cal.Document.Blocks.Where(x => x.TaskId != a).ToList());
        Assert.True(cal.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(doc)));

        Assert.Null(cal.Document.FindByTaskId(a));
        Assert.NotNull(cal.Document.FindByTaskId(b));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task A_chalkboard_still_deletes_on_completion_under_delete_policy()
    {
        var player = await World.JoinPlayer("ChalkDel");
        var (board, docId, a, _) = await Seed<BlockEntityScribeChalkboard>(player, World.Spawn.Offset(5, 0, 0), "scribe:chalkboard-north");

        Mod.CompleteTaskForPlayer(player.Player, docId, a, ScribeCompletionPolicy.Delete);

        Assert.Null(board.Document.FindByTaskId(a));
    }
}

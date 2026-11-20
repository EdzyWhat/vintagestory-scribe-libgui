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

    // ── Adding a dated task from the Calendar view ─────────────────────────────────────────────────

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_a_dated_task_lands_dated_at_the_new_task_position()
    {
        var player = await World.JoinPlayer("CalAddDated");
        var (cal, docId, a, b) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.AddDatedTaskForPlayer(player.Player, docId, "  Plant flax ", 3, 5, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedTaskForPlayer(player.Player, docId, "Reap flax", 3, 6, 2, ScribeNewTaskInsert.Bottom);

        var texts = cal.Document.Blocks.Select(x => x.Text).ToArray();
        Assert.Equal(new[] { "Plant flax", "A", "B", "Reap flax" }, texts);
        Assert.Equal(ScribeDate.Create(3, 5, 9), cal.Document.Blocks[0].Date);
        Assert.Equal(ScribeDate.Create(3, 6, 2), cal.Document.Blocks[3].Date);
        Assert.False(cal.Document.Blocks[0].RepeatYearly);
        Assert.Equal(new[] { a, b }, cal.Document.Blocks.Skip(1).Take(2).Select(x => x.TaskId));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_a_dated_task_is_refused_while_another_player_holds_the_editor()
    {
        var holder = await World.JoinPlayer("CalAddHolder");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(holder, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");
        var other = await World.JoinPlayer("CalAddOther");

        Mod.AddDatedTaskForPlayer(other.Player, docId, "Blocked", 3, 5, 9, ScribeNewTaskInsert.Top);

        Assert.Equal(2, cal.Document.Blocks.Count);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_a_dated_task_with_blank_text_or_a_bad_date_creates_nothing()
    {
        var player = await World.JoinPlayer("CalAddBlank");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.AddDatedTaskForPlayer(player.Player, docId, "   ", 3, 5, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedTaskForPlayer(player.Player, docId, "Bad month", 3, 13, 9, ScribeNewTaskInsert.Top);

        Assert.Equal(2, cal.Document.Blocks.Count);
    }

    // ── Adding Handbook-built blocks from the Calendar view ────────────────────────────────────────

    private static byte[] Pack(params ScribeBlock[] blocks)
    {
        var doc = new ScribeDocument();
        doc.ReplaceBlocks(blocks.ToList());
        return ScribeDocumentCodec.Serialize(doc);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_a_tracker_and_a_link_lands_each_dated_at_the_new_task_position()
    {
        var player = await World.JoinPlayer("CalAddKinds");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.AddDatedBlocksForPlayer(player.Player, docId,
            Pack(new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:ingot-copper", targetQuantity: 1)),
            3, 5, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedBlocksForPlayer(player.Player, docId,
            Pack(new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:ingot-copper")),
            3, 5, 9, ScribeNewTaskInsert.Bottom);

        Assert.Equal(4, cal.Document.Blocks.Count);
        Assert.Equal(ScribeBlockKind.Tracker, cal.Document.Blocks[0].Kind);
        Assert.Equal(ScribeDate.Create(3, 5, 9), cal.Document.Blocks[0].Date);
        Assert.Equal(ScribeBlockKind.Link, cal.Document.Blocks[3].Kind);
        Assert.Equal(ScribeDate.Create(3, 5, 9), cal.Document.Blocks[3].Date);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_a_craft_dates_its_ingredients_and_leaves_the_parent_undated()
    {
        var player = await World.JoinPlayer("CalAddCraft");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");

        Mod.AddDatedBlocksForPlayer(player.Player, docId,
            Pack(new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:ingot-copper", recipeSignature: "sig"),
                new ScribeBlock(ScribeBlockKind.Tracker, "", depth: 1, targetItemCode: "game:ore-copper", targetQuantity: 2),
                new ScribeBlock(ScribeBlockKind.Tracker, "", depth: 1, targetItemCode: "game:stick", targetQuantity: 1)),
            3, 5, 9, ScribeNewTaskInsert.Top);

        Assert.Equal(5, cal.Document.Blocks.Count);
        Assert.Equal(ScribeBlockKind.Craft, cal.Document.Blocks[0].Kind);
        Assert.Null(cal.Document.Blocks[0].Date);
        Assert.Equal(ScribeDate.Create(3, 5, 9), cal.Document.Blocks[1].Date);
        Assert.Equal(ScribeDate.Create(3, 5, 9), cal.Document.Blocks[2].Date);
        Assert.Equal(1, cal.Document.Blocks[1].Depth);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_blocks_is_refused_while_another_player_holds_the_editor()
    {
        var holder = await World.JoinPlayer("CalBlkHolder");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(holder, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");
        var other = await World.JoinPlayer("CalBlkOther");

        Mod.AddDatedBlocksForPlayer(other.Player, docId,
            Pack(new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:ingot-copper")),
            3, 5, 9, ScribeNewTaskInsert.Top);

        Assert.Equal(2, cal.Document.Blocks.Count);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Adding_blocks_with_a_bad_date_or_a_kind_it_does_not_accept_creates_nothing()
    {
        var player = await World.JoinPlayer("CalBlkBad");
        var (cal, docId, _, _) = await Seed<BlockEntityScribeCalendar>(player, World.Spawn.Offset(5, 0, 0), "scribe:calendar-north");
        var link = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:ingot-copper");

        Mod.AddDatedBlocksForPlayer(player.Player, docId, Pack(link), 3, 13, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedBlocksForPlayer(player.Player, docId, Pack(new ScribeBlock(ScribeBlockKind.Task, "Sneaky")),
            3, 5, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedBlocksForPlayer(player.Player, docId, new byte[] { 1, 2, 3 }, 3, 5, 9, ScribeNewTaskInsert.Top);
        Mod.AddDatedBlocksForPlayer(player.Player, docId, null, 3, 5, 9, ScribeNewTaskInsert.Top);

        Assert.Equal(2, cal.Document.Blocks.Count);
    }
}

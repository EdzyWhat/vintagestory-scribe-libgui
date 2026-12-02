using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace Integration.Tests;

/// <summary>
/// The dated-task Mod adapter against a real world calendar: today's date and year numbering, the display
/// formatter versus the server's identity stamp, and the import validator keeping a date when it degrades
/// an unresolved block.
/// </summary>
public class DatedTaskScenarios : AtlasScenarioBase
{
    [AtlasScenario]
    public void WorldCalendar_TodayMatchesTheGameCalendar_WithYearsCountedFromOne()
    {
        var world = World.Api.World;
        var cal = world.Calendar;

        var today = ScribeWorldCalendar.Today(world);

        Assert.Equal((int)cal.MonthName, today.Month);
        // Calendar.Year counts whole years elapsed from 0 (it never adds IGameCalendar.StartYear).
        Assert.Equal(cal.Year + 1, today.Year);
        Assert.Equal(cal.DaysPerMonth, ScribeWorldCalendar.Shape(world).DaysPerMonth);
    }

    [AtlasScenario]
    public void FormatDate_ServerStamp_KeepsItsExistingForm()
    {
        var sapi = World.Api;
        var cal = sapi.World.Calendar;
        int dayOfMonth = (int)(cal.TotalDays % cal.DaysPerMonth) + 1;
        string expected = Lang.Get("scribe:date-format", dayOfMonth, Lang.Get("month-" + cal.MonthName), cal.Year);

        Assert.Equal(expected, NotebookHost.FormatDate(sapi));
    }

    [AtlasScenario]
    public void FormatDateFromTimestamp_FirstDay_ShowsYearOne_InEachOrder()
    {
        var world = World.Api.World;
        string january = Lang.Get("month-" + EnumMonth.January);

        Assert.Equal(Lang.Get("scribe:date-format", 1, january, 1),
            NotebookHost.FormatDateFromTimestamp(world, 0, ScribeDateOrder.LanguageDefault));
        Assert.Equal(Lang.Get("scribe:date-format-mdy", 1, january, 1),
            NotebookHost.FormatDateFromTimestamp(world, 0, ScribeDateOrder.MonthDayYear));
        Assert.Equal(Lang.Get("scribe:date-format-ymd", 1, january, 1),
            NotebookHost.FormatDateFromTimestamp(world, 0, ScribeDateOrder.YearMonthDay));
    }

    [AtlasScenario]
    public void ImportValidator_DegradedTracker_KeepsItsDate()
    {
        var doc = new ScribeDocument();
        doc.AddTracker("game:no-such-item-anywhere", 3);
        doc.Blocks[0].Date = ScribeDate.Create(3, 5, 25);
        doc.AddTask("Repeats");
        doc.Blocks[1].Date = ScribeDate.Create(3, 5, 25);
        doc.Blocks[1].Repeat = ScribeRepeat.Monthly;

        var result = ScribeImportValidator.Validate(World.Api.World, doc);

        Assert.Equal(1, result.Degraded);
        var block = result.Document.Blocks[0];
        Assert.Equal(ScribeBlockKind.Task, block.Kind);
        Assert.Equal(ScribeDate.Create(3, 5, 25), block.Date);
        Assert.Null(block.Repeat); // a Tracker never carried a rule
        Assert.Equal(ScribeRepeat.Monthly, result.Document.Blocks[1].Repeat);
    }

    // ── Server date operations and completion ──────────────────────────────────────────

    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    /// <summary>Places a lectern holding a Task, a Note and a second Task, written by <paramref name="editor"/>
    /// (who then holds the editor lock).</summary>
    private async Task<(BlockEntityScribeLectern lectern, Guid docId, Guid taskId, Guid noteId)> SeedLectern(
        ITestPlayer editor, Vintagestory.API.MathTools.BlockPos pos)
    {
        World.SetBlock("scribe:scribelectern", pos);
        await World.Ticks(2);
        var lectern = World.BlockEntityAt<BlockEntityScribeLectern>(pos);
        Assert.NotNull(lectern);

        lectern!.OnRightClick(editor.Player, wantEditor: true, quickAdd: false);
        var doc = new ScribeDocument();
        doc.AddTask("Pay the toll");
        doc.ReplaceBlocks(doc.Blocks.Append(new ScribeBlock(ScribeBlockKind.Text, "Remember the toll")).ToList());
        Assert.True(lectern.ApplyEdit(editor.Player, ScribeDocumentCodec.Serialize(doc)));
        return (lectern, lectern.Document.DocId, lectern.Document.Blocks[0].TaskId, lectern.Document.Blocks[1].TaskId);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetDate_Clear_AndRepeat_ApplyToADatableTask_KeepingThePin()
    {
        var player = await World.JoinPlayer("DateOps1");
        var (lectern, docId, taskId, _) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true);

        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetDate, 3, 5, 25);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, repeat: true);
        var block = lectern.Document.FindByTaskId(taskId)!;
        Assert.Equal(ScribeDate.Create(3, 5, 25), block.Date);
        Assert.True(block.RepeatYearly);

        // Changing the date keeps the repeat flag.
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetDate, 4, 1, 2);
        block = lectern.Document.FindByTaskId(taskId)!;
        Assert.Equal(ScribeDate.Create(4, 1, 2), block.Date);
        Assert.True(block.RepeatYearly);

        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.ClearDate);
        block = lectern.Document.FindByTaskId(taskId)!;
        Assert.Null(block.Date);
        Assert.False(block.RepeatYearly);
        Assert.True(Mod.PinStore!.IsPinned(player.Player.PlayerUID, docId, taskId));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetDate_IsRefused_ForNotesUnknownTasksInvalidDatesAndUndatedRepeat()
    {
        var player = await World.JoinPlayer("DateOps2");
        var (lectern, docId, taskId, noteId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));

        Mod.SetTaskDateForPlayer(player.Player, docId, noteId, ScribeDateOperation.SetDate, 1, 1, 1);
        Mod.SetTaskDateForPlayer(player.Player, docId, Guid.NewGuid(), ScribeDateOperation.SetDate, 1, 1, 1);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetDate, 0, 13, 300);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, repeat: true);

        Assert.Null(lectern.Document.FindByTaskId(noteId)!.Date);
        var task = lectern.Document.FindByTaskId(taskId)!;
        Assert.Null(task.Date);
        Assert.False(task.RepeatYearly);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetDate_Clear_ApplyToATrackerAndLink_ButRepeatIsRefused()
    {
        var player = await World.JoinPlayer("DateOps5");
        var (lectern, docId, _, _) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        var doc = lectern.Document;
        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2);
        var link = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "handbook:page");
        doc.ReplaceBlocks(doc.Blocks.Append(tracker).Append(link).ToList());
        Assert.True(lectern.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(doc)));

        foreach (var id in new[] { tracker.TaskId, link.TaskId })
        {
            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.SetDate, 3, 5, 25);
            Assert.Equal(ScribeDate.Create(3, 5, 25), lectern.Document.FindByTaskId(id)!.Date);

            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.SetRepeat, repeat: true);
            Assert.False(lectern.Document.FindByTaskId(id)!.RepeatYearly);

            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.SetDate, 4, 1, 2);
            Assert.Equal(ScribeDate.Create(4, 1, 2), lectern.Document.FindByTaskId(id)!.Date);

            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.ClearDate);
            Assert.Null(lectern.Document.FindByTaskId(id)!.Date);
        }
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetRepeat_Clear_IsRefusedOnADatedTrackerAndLink_AndDatesStayRefusedOnNotesAndAssignedRows()
    {
        var player = await World.JoinPlayer("DateOps6");
        var (lectern, docId, _, noteId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        var date = ScribeDate.Create(3, 5, 25);
        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2, date: date);
        var link = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "handbook:page", date: date);
        var craft = new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:ingot-copper", recipeSignature: "sig");
        var assignedCraft = new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:ingot-copper", recipeSignature: "sig",
            assignment: new ScribeAssignment("uid", "Name"));
        var assigned = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2,
            assignment: new ScribeAssignment("uid", "Name"));
        var doc = lectern.Document;
        doc.ReplaceBlocks(doc.Blocks.Append(tracker).Append(link).Append(craft).Append(assignedCraft).Append(assigned).ToList());
        Assert.True(lectern.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(doc)));

        // A stored repeat flag cannot be cleared through the date message on a Tracker or Link either, and the date stays.
        foreach (var id in new[] { tracker.TaskId, link.TaskId })
        {
            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.SetRepeat, repeat: false);
            var block = lectern.Document.FindByTaskId(id)!;
            Assert.Equal(date, block.Date);
            Assert.False(block.RepeatYearly);
        }

        // A Craft is dated, changed and cleared like a Tracker, and a repeat on it is refused.
        Mod.SetTaskDateForPlayer(player.Player, docId, craft.TaskId, ScribeDateOperation.SetDate, 4, 1, 2);
        Assert.Equal(ScribeDate.Create(4, 1, 2), lectern.Document.FindByTaskId(craft.TaskId)!.Date);
        Mod.SetTaskDateForPlayer(player.Player, docId, craft.TaskId, ScribeDateOperation.SetDate, 5, 2, 3);
        Assert.Equal(ScribeDate.Create(5, 2, 3), lectern.Document.FindByTaskId(craft.TaskId)!.Date);
        Mod.SetTaskDateForPlayer(player.Player, docId, craft.TaskId, ScribeDateOperation.SetRepeat, repeat: true);
        Assert.False(lectern.Document.FindByTaskId(craft.TaskId)!.RepeatYearly);
        Mod.SetTaskDateForPlayer(player.Player, docId, craft.TaskId, ScribeDateOperation.ClearDate);
        Assert.Null(lectern.Document.FindByTaskId(craft.TaskId)!.Date);

        foreach (var id in new[] { noteId, assignedCraft.TaskId, assigned.TaskId })
        {
            Mod.SetTaskDateForPlayer(player.Player, docId, id, ScribeDateOperation.SetDate, 4, 1, 2);
            Assert.Null(lectern.Document.FindByTaskId(id)!.Date);
        }
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetDate_IsRefused_WhileAnotherPlayerHoldsTheEditorLock()
    {
        var holder = await World.JoinPlayer("DateHolder");
        var other = await World.JoinPlayer("DateOther");
        var (lectern, docId, taskId, _) = await SeedLectern(holder, World.Spawn.Offset(5, 0, 0));

        Mod.SetTaskDateForPlayer(other.Player, docId, taskId, ScribeDateOperation.SetDate, 2, 2, 2);

        Assert.Null(lectern.Document.FindByTaskId(taskId)!.Date);

        // The holder is not "another player" to themselves.
        Mod.SetTaskDateForPlayer(holder.Player, docId, taskId, ScribeDateOperation.SetDate, 2, 2, 2);
        Assert.Equal(ScribeDate.Create(2, 2, 2), lectern.Document.FindByTaskId(taskId)!.Date);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task EditorSave_KeepsADateAndRepeatFlag()
    {
        var player = await World.JoinPlayer("DateOps4");
        var (lectern, _, taskId, _) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));

        Assert.True(ScribeDocumentCodec.TryDeserialize(ScribeDocumentCodec.Serialize(lectern.Document), out var doc));
        doc!.TrySetTaskDate(taskId, ScribeDate.Create(7, 12, 31));
        doc.TrySetTaskRepeat(taskId, ScribeRepeat.Yearly);
        Assert.True(lectern.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(doc)));

        var block = lectern.Document.FindByTaskId(taskId)!;
        Assert.Equal(ScribeDate.Create(7, 12, 31), block.Date);
        Assert.True(block.RepeatYearly);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task CompletingARepeatingTask_UnderDelete_DeletesIt_AndLeavesTheOtherTasks()
    {
        var player = await World.JoinPlayer("DateRepeat1");
        var (lectern, docId, taskId, noteId) = await SeedLectern(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetDate, 1, 1, 1);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, repeat: true);

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Delete);

        Assert.Null(lectern.Document.FindByTaskId(taskId));
        Assert.NotNull(lectern.Document.FindByTaskId(noteId));
        Assert.False(Mod.PinStore!.IsPinned(player.Player.PlayerUID, docId, taskId));
    }

    [AtlasScenario]
    public void ChipColors_AreFourDistinctValues()
    {
        var colors = new[]
        {
            ScribeRowConstants.DateChipDue, ScribeRowConstants.DateChipOverdue,
            ScribeRowConstants.DateChipUpcoming, ScribeRowConstants.DateChipDone,
        };
        Assert.Equal(4, colors.Distinct().Count());
        Assert.Equal(ScribeRowConstants.DateChipOverdue, ScribeRowConstants.DateChipColor(ScribeDateStatusKind.Overdue));
    }

    // ── Dating a Tracker and a Link through the server path ────────────────────────────────────────

    [AtlasScenario(RollbackWorld = true)]
    public async Task TrackerAndLink_CanBeDatedChangedAndCleared_ButNeverRepeat_AndNoteAndAssignedStayUndatable()
    {
        var player = await World.JoinPlayer("DateKinds");
        var mod = World.Api.ModLoader.GetModSystem<ScribeModSystem>();
        var pos = World.Spawn.Offset(5, 0, 0);
        World.SetBlock("scribe:scribelectern", pos);
        await World.Ticks(2);
        var lectern = World.BlockEntityAt<BlockEntityScribeLectern>(pos);
        Assert.NotNull(lectern);
        lectern!.OnRightClick(player.Player, wantEditor: true, quickAdd: false);

        var seed = new ScribeDocument();
        seed.ReplaceBlocks(new List<ScribeBlock>
        {
            new(ScribeBlockKind.Tracker, "", targetItemCode: "game:ingot-copper", targetQuantity: 2),
            new(ScribeBlockKind.Link, "", linkTarget: "game:ingot-copper"),
            new(ScribeBlockKind.Text, "A note"),
            new(ScribeBlockKind.Tracker, "", targetItemCode: "game:ingot-tin", targetQuantity: 1,
                assignment: new ScribeAssignment("assigner", "Year 1, Day 1")),
        });
        Assert.True(lectern.ApplyEdit(player.Player, ScribeDocumentCodec.Serialize(seed)));
        var docId = lectern.Document.DocId;
        var ids = lectern.Document.Blocks.Select(b => b.TaskId).ToArray();
        ScribeBlock Block(int i) => lectern.Document.FindByTaskId(ids[i])!;

        foreach (int i in new[] { 0, 1 })
        {
            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.SetDate, 3, 5, 9);
            Assert.Equal(ScribeDate.Create(3, 5, 9), Block(i).Date);

            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.SetDate, 4, 1, 2);
            Assert.Equal(ScribeDate.Create(4, 1, 2), Block(i).Date);

            // A repeat set and a repeat clear are both refused; the block is unchanged.
            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.SetRepeat, rule: ScribeRepeat.Daily, useRule: true);
            Assert.Null(Block(i).Repeat);
            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.SetRepeat, repeat: false);
            Assert.Null(Block(i).Repeat);
            Assert.Equal(ScribeDate.Create(4, 1, 2), Block(i).Date);

            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.ClearDate);
            Assert.Null(Block(i).Date);
        }

        // A note and an assigned Tracker refuse a date.
        Assert.NotNull(Block(3).Assignment);
        foreach (int i in new[] { 2, 3 })
        {
            mod.SetTaskDateForPlayer(player.Player, docId, ids[i], ScribeDateOperation.SetDate, 3, 5, 9);
            Assert.Null(Block(i).Date);
        }
    }
}

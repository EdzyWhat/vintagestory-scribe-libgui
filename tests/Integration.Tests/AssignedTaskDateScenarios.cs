using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;
using Vintagestory.API.Common;

namespace Integration.Tests;

/// <summary>
/// The assigner's due date on an assignment: built into the batch row, kept on the store record, placed on
/// accept, shown on the pin snapshot, and never changed by the assignee. Driven through the production entry
/// points the network handlers delegate to, since Atlas does not simulate packets.
/// </summary>
public class AssignedTaskDateScenarios : AtlasScenarioBase
{
    private static readonly ScribeDate Due = ScribeDate.Create(3, 5, 25);

    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    private ItemStack Notebook() =>
        new(World.Api.World.GetItem(new AssetLocation("scribe", "scribenotebook"))!, 1);

    private ItemStack BlankNotice() =>
        new(World.Api.World.GetItem(new AssetLocation("scribe", "tasknotice"))!, 1);

    private static ScribeBlock PlainTask(string text, ScribeDate? date, bool repeat = false) =>
        new(ScribeBlockKind.Task, text, date: date, repeat: repeat ? ScribeRepeat.Yearly : null);

    private static ScribeBlock AssignedTask(string text, ScribeDate? date) =>
        new(ScribeBlockKind.Task, text, date: date, assignment: new ScribeAssignment("original-assigner", "Year 1, Day 1"));

    private static Guid IdOf(ScribeAssignmentBatchRow row) => new(row.AssignmentId!);

    // ── The batch row builder ──────────────────────────────────────────────────────────────

    [AtlasScenario]
    public void BatchRowBuilder_SendsAPlainRowsDueDate_AndNeverARepeat()
    {
        var dated = ScribeAssignmentBatchRow.FromStagedBlock(PlainTask("a", Due));
        Assert.Equal(Due, dated.DueDate());

        var repeating = ScribeAssignmentBatchRow.FromStagedBlock(PlainTask("b", Due, repeat: true));
        Assert.Equal(Due, repeating.DueDate());
        Assert.DoesNotContain("RepeatYearly", typeof(ScribeAssignmentBatchRow).GetProperties().Select(p => p.Name));

        Assert.Null(ScribeAssignmentBatchRow.FromStagedBlock(AssignedTask("c", Due)).DueDate());
        Assert.Null(ScribeAssignmentBatchRow.FromStagedBlock(PlainTask("d", null)).DueDate());
        var tracker = new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2, date: Due);
        Assert.Equal(Due, ScribeAssignmentBatchRow.FromStagedBlock(tracker).DueDate());
        var link = new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "handbook:page", date: Due);
        Assert.Equal(Due, ScribeAssignmentBatchRow.FromStagedBlock(link).DueDate());
        var note = new ScribeBlock(ScribeBlockKind.Text, "n", date: Due);
        Assert.Null(ScribeAssignmentBatchRow.FromStagedBlock(note).DueDate());
    }

    [AtlasScenario]
    public void BatchRow_AnInvalidOrNonDatableDate_ReadsAsUndated()
    {
        Assert.Null(new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Task, Year = 3, Month = 13, Day = 5 }.DueDate());
        Assert.Null(new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Task }.DueDate());
        Assert.Equal(ScribeDate.Create(3, 5, 25),
            new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Tracker, Year = 3, Month = 5, Day = 25 }.DueDate());
        Assert.Equal(ScribeDate.Create(3, 5, 25),
            new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Link, Year = 3, Month = 5, Day = 25 }.DueDate());
        Assert.Null(new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Text, Year = 3, Month = 5, Day = 25 }.DueDate());
        // A day past the month's length is a valid stored value.
        Assert.Equal(ScribeDate.Create(3, 5, 40),
            new ScribeAssignmentBatchRow { Kind = (byte)ScribeBlockKind.Task, Year = 3, Month = 5, Day = 40 }.DueDate());
    }

    // ── Local inbox: send, accept, and the assignee changing nothing ───────────────────────

    [AtlasScenario(RollbackWorld = true)]
    public async Task LocalInbox_CarriesTheDueDate_ThroughSendAndAccept_AndTheAssigneeCannotChangeIt()
    {
        var assigner = await World.JoinPlayer("DueAssigner1");
        var assignee = await World.JoinPlayer("DueAssignee1");
        var pos = World.Spawn.Offset(4, 0, 0);

        var rows = new[]
        {
            PlainTask("Dated", Due), PlainTask("Undated", null), PlainTask("Repeating", Due, repeat: true),
            AssignedTask("Re-sent", Due),
            new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2, date: Due),
            new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "handbook:page", date: Due),
        }.Select(ScribeAssignmentBatchRow.FromStagedBlock).ToList();
        rows.Add(new ScribeAssignmentBatchRow
        {
            AssignmentId = Guid.NewGuid().ToByteArray(), Kind = (byte)ScribeBlockKind.Task, Text = "Bad month",
            Year = 3, Month = 13, Day = 5,
        });
        rows.Add(new ScribeAssignmentBatchRow
        {
            AssignmentId = Guid.NewGuid().ToByteArray(), Kind = (byte)ScribeBlockKind.Task, Text = "Long day",
            Year = 3, Month = 5, Day = 40,
        });

        Mod.SendAssignmentBatch(assigner.Player, new ScribeSendAssignmentBatchMessage
        {
            X = pos.X, Y = pos.Y, Z = pos.Z, StagingSlot = BlockEntityAssignmentDesk.StagingSlotIndex,
            TargetPlayerUid = assignee.Player.PlayerUID,
            DeliveryChoice = (byte)ScribeDeliveryChoice.LocalInboxes,
            Rows = rows,
        });

        var store = Mod.AssignmentStore!;
        var expected = new ScribeDate?[] { Due, null, Due, null, Due, Due, null, ScribeDate.Create(3, 5, 40) };
        for (int i = 0; i < rows.Count; i++)
        {
            var record = store.TryGet(IdOf(rows[i]));
            Assert.NotNull(record);
            Assert.Equal(expected[i], record!.Date);
            Assert.False(record.RepeatYearly);
        }

        // The assignee accepts everything into a notebook; each placed block carries its record's due date.
        var hotbar = assignee.Player.InventoryManager.GetHotbarInventory();
        hotbar[0]!.Itemstack = Notebook();
        hotbar[0]!.MarkDirty();
        foreach (var row in rows)
        {
            Mod.ApplyAssignmentAction(assignee.Player, new ScribeAssignmentActionMessage
            {
                AssignmentId = row.AssignmentId, Action = (byte)ScribeAssignmentAction.Accept,
                TargetInventoryId = hotbar.InventoryID, TargetSlotId = 0,
            });
        }

        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[0]!.Itemstack!, out var placed));
        for (int i = 0; i < rows.Count; i++)
        {
            var block = placed!.FindByTaskId(IdOf(rows[i]));
            Assert.NotNull(block);
            Assert.Equal(expected[i], block!.Date);
            Assert.False(block.RepeatYearly);
        }

        // The assignee's date operations on an assigned task change nothing.
        var docId = placed!.DocId;
        var datedId = IdOf(rows[0]);
        Mod.SetTaskDateForPlayer(assignee.Player, docId, datedId, ScribeDateOperation.SetDate, 4, 1, 2);
        Mod.SetTaskDateForPlayer(assignee.Player, docId, datedId, ScribeDateOperation.ClearDate);
        Mod.SetTaskDateForPlayer(assignee.Player, docId, datedId, ScribeDateOperation.SetRepeat, repeat: true);
        var undatedId = IdOf(rows[1]);
        Mod.SetTaskDateForPlayer(assignee.Player, docId, undatedId, ScribeDateOperation.SetDate, 4, 1, 2);
        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[0]!.Itemstack!, out var after));
        Assert.Equal(Due, after!.FindByTaskId(datedId)!.Date);
        Assert.False(after.FindByTaskId(datedId)!.RepeatYearly);
        Assert.Null(after.FindByTaskId(undatedId)!.Date);

        // The accepted copy of a dated Tracker and Link is assigned, so the assignee cannot date or clear it.
        foreach (var row in new[] { rows[4], rows[5] })
        {
            var id = IdOf(row);
            Assert.False(ScribeDateRules.IsDatable(placed.FindByTaskId(id)!));
            Mod.SetTaskDateForPlayer(assignee.Player, docId, id, ScribeDateOperation.ClearDate);
        }
        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[0]!.Itemstack!, out var stillDated));
        Assert.Equal(Due, stillDated!.FindByTaskId(IdOf(rows[4]))!.Date);
        Assert.Equal(Due, stillDated.FindByTaskId(IdOf(rows[5]))!.Date);

        // Checking the task off leaves its due date on the record and the block.
        Mod.CompleteTaskForPlayer(assignee.Player, docId, datedId, ScribeCompletionPolicy.Keep);
        Assert.Equal(Due, store.TryGet(datedId)!.Date);
        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[0]!.Itemstack!, out var checkedDoc));
        Assert.Equal(Due, checkedDoc!.FindByTaskId(datedId)!.Date);
    }

    // ── Task Notice: sealed blocks and accept ──────────────────────────────────────────────

    [AtlasScenario(RollbackWorld = true)]
    public async Task Notice_SealsEachRowsDueDate_AndAcceptPlacesTheRecordsDate()
    {
        var assigner = await World.JoinPlayer("DueAssigner2");
        var assignee = await World.JoinPlayer("DueAssignee2");
        var deskPos = World.Spawn.Offset(4, 0, 0);
        World.SetBlock("scribe:scribeassignmentdesk", deskPos);
        await World.Ticks(2);
        var desk = World.BlockEntityAt<BlockEntityAssignmentDesk>(deskPos);
        Assert.NotNull(desk);
        desk!.Inventory[BlockEntityAssignmentDesk.NoticeSupplySlotIndex].Itemstack = BlankNotice();
        desk.Inventory[BlockEntityAssignmentDesk.NoticeSupplySlotIndex].MarkDirty();

        var rows = new[]
        {
            PlainTask("Dated", Due), PlainTask("Undated", null),
            new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log-oak-ud", targetQuantity: 2, date: Due),
            new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "handbook:page", date: Due),
        }.Select(ScribeAssignmentBatchRow.FromStagedBlock).ToList();
        rows.Add(new ScribeAssignmentBatchRow
        {
            AssignmentId = Guid.NewGuid().ToByteArray(), Kind = (byte)ScribeBlockKind.Task, Text = "Bad month",
            Year = 3, Month = 13, Day = 5,
        });
        Mod.SendAssignmentBatch(assigner.Player, new ScribeSendAssignmentBatchMessage
        {
            X = deskPos.X, Y = deskPos.Y, Z = deskPos.Z, StagingSlot = BlockEntityAssignmentDesk.StagingSlotIndex,
            TargetPlayerUid = assignee.Player.PlayerUID,
            DeliveryChoice = (byte)ScribeDeliveryChoice.SendNotice,
            Rows = rows,
        });

        var outputSlot = desk.Inventory[BlockEntityAssignmentDesk.NoticeOutputSlotIndex];
        Assert.True(ScribeDocumentAttributes.TryReadFrom(outputSlot.Itemstack!, out var sealedDoc));
        Assert.Equal(new ScribeDate?[] { Due, null, Due, Due, null }, rows.Select(r => sealedDoc!.FindByTaskId(IdOf(r))!.Date));

        var store = Mod.AssignmentStore!;
        Assert.Equal(new ScribeDate?[] { Due, null, Due, Due, null }, rows.Select(r => store.TryGet(IdOf(r))!.Date));

        // Receipt keeps the due date on the record.
        var sealedNotice = outputSlot.Itemstack;
        outputSlot.Itemstack = null;
        var hotbar = assignee.Player.InventoryManager.GetHotbarInventory();
        hotbar[0]!.Itemstack = sealedNotice!;
        hotbar[0]!.MarkDirty();
        Mod.MarkReceivedForCarriedNotices(assignee.Player);
        Assert.Equal(Due, store.TryGet(IdOf(rows[0]))!.Date);

        // Accept places the record's date even when the sealed block carried none.
        var datedRecord = store.TryGet(IdOf(rows[0]))!;
        var sealedBlock = sealedDoc!.FindByTaskId(IdOf(rows[0]))!;
        sealedBlock.Date = null;
        ScribeDocumentAttributes.WriteTo(hotbar[0]!.Itemstack!, sealedDoc);

        hotbar[1]!.Itemstack = Notebook();
        hotbar[1]!.MarkDirty();
        Mod.ApplyTaskNoticeAction(assignee.Player, new ScribeTaskNoticeActionMessage
        {
            SourceInventoryId = hotbar.InventoryID, SourceSlotId = 0,
            Action = (byte)ScribeAssignmentAction.Accept,
            TargetInventoryId = hotbar.InventoryID, TargetSlotId = 1,
            NewTaskInsert = (byte)ScribeNewTaskInsert.Top,
        });

        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[1]!.Itemstack!, out var placed));
        Assert.Equal(datedRecord.Date, placed!.FindByTaskId(IdOf(rows[0]))!.Date);
        Assert.Null(placed.FindByTaskId(IdOf(rows[1]))!.Date);
    }

    // ── Pin snapshot and an honest editor save ─────────────────────────────────────────────

    [AtlasScenario(RollbackWorld = true)]
    public async Task AssigneesPin_CarriesTheDueDate_AndAnHonestEditorSaveKeepsIt()
    {
        var assigner = await World.JoinPlayer("DueAssigner3");
        var assignee = await World.JoinPlayer("DueAssignee3");
        var pos = World.Spawn.Offset(4, 0, 0);
        var row = ScribeAssignmentBatchRow.FromStagedBlock(PlainTask("Pay the toll", Due));
        Mod.SendAssignmentBatch(assigner.Player, new ScribeSendAssignmentBatchMessage
        {
            X = pos.X, Y = pos.Y, Z = pos.Z, StagingSlot = BlockEntityAssignmentDesk.StagingSlotIndex,
            TargetPlayerUid = assignee.Player.PlayerUID,
            DeliveryChoice = (byte)ScribeDeliveryChoice.LocalInboxes,
            Rows = new List<ScribeAssignmentBatchRow> { row },
        });

        var hotbar = assignee.Player.InventoryManager.GetHotbarInventory();
        hotbar[0]!.Itemstack = Notebook();
        hotbar[0]!.MarkDirty();
        Mod.ApplyAssignmentAction(assignee.Player, new ScribeAssignmentActionMessage
        {
            AssignmentId = row.AssignmentId, Action = (byte)ScribeAssignmentAction.Accept,
            TargetInventoryId = hotbar.InventoryID, TargetSlotId = 0,
        });
        Assert.True(ScribeDocumentAttributes.TryReadFrom(hotbar[0]!.Itemstack!, out var placed));

        Mod.SetPinForPlayer(assignee.Player, placed!.DocId, IdOf(row), pinned: true);
        var pin = Mod.PinStore!.GetPin(assignee.Player.PlayerUID, placed.DocId, IdOf(row));
        Assert.NotNull(pin);
        Assert.Equal(Due, pin!.Date);
        Assert.True(ScribeDateRules.PinShowsDate(pin));
        Assert.False(ScribeDateRules.PinCanDate(pin));

        // The editor sends the whole document back: a round trip with no edit keeps the due date.
        Assert.True(ScribeDocumentCodec.TryDeserialize(ScribeDocumentCodec.Serialize(placed), out var copy));
        Assert.Equal(Due, copy!.FindByTaskId(IdOf(row))!.Date);
    }
}

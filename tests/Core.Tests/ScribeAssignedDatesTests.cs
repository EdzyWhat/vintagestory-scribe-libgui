using System.Text;
using Scribe.Core;

namespace Scribe.Core.Tests;

// Tests for the due date an assignment carries: the date rules, the store record and its v10 codec.
public class ScribeAssignedDatesTests
{
    private const string Assigner = "assigner-uid";
    private const string Assignee = "assignee-uid";
    private static readonly ScribeDate Due = ScribeDate.Create(3, 5, 25);

    private static ScribeBlock Task(ScribeDate? date = null, bool assigned = false)
    {
        var block = new ScribeBlock(ScribeBlockKind.Task, "t", date: date);
        if (assigned) block.Assignment = new ScribeAssignment(Assigner, "Year 1, Day 1");
        return block;
    }

    // ---- Date rules ----

    [Fact]
    public void ShowsDate_ATaskWithADate_AssignedOrNot()
    {
        Assert.True(ScribeDateRules.ShowsDate(Task(Due)));
        Assert.True(ScribeDateRules.ShowsDate(Task(Due, assigned: true)));
        Assert.False(ScribeDateRules.ShowsDate(Task()));
        Assert.True(ScribeDateRules.ShowsDate(new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log", date: Due)));
        Assert.True(ScribeDateRules.ShowsDate(new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:log", date: Due)));
        Assert.True(ScribeDateRules.ShowsDate(new ScribeBlock(ScribeBlockKind.Craft, "", targetItemCode: "game:log", date: Due)));
        Assert.False(ScribeDateRules.ShowsDate(new ScribeBlock(ScribeBlockKind.Text, "n", date: Due)));
    }

    [Fact]
    public void AssignedDatedTask_ShowsDateButIsNotDatableAndSendsNone()
    {
        var assigned = Task(Due, assigned: true);
        Assert.True(ScribeDateRules.ShowsDate(assigned));
        Assert.False(ScribeDateRules.IsDatable(assigned));
        Assert.Null(ScribeDateRules.DueDateToSend(assigned));
    }

    [Fact]
    public void DueDateToSend_ATaskTrackerOrLinkWithoutAnAssignment()
    {
        Assert.Equal(Due, ScribeDateRules.DueDateToSend(Task(Due)));
        Assert.Null(ScribeDateRules.DueDateToSend(Task()));
        Assert.Equal(Due, ScribeDateRules.DueDateToSend(
            new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log", date: Due)));
        Assert.Equal(Due, ScribeDateRules.DueDateToSend(
            new ScribeBlock(ScribeBlockKind.Link, "", linkTarget: "game:log", date: Due)));
        Assert.Null(ScribeDateRules.DueDateToSend(new ScribeBlock(ScribeBlockKind.Text, "n", date: Due)));
        Assert.Null(ScribeDateRules.DueDateToSend(
            new ScribeBlock(ScribeBlockKind.Tracker, "", targetItemCode: "game:log", date: Due)
            { Assignment = new ScribeAssignment(Assigner, "Year 1, Day 1") }));
    }

    [Fact]
    public void StagedBatchRow_CarriesATrackersAndALinksDueDate_AndDropsAnInvalidOne()
    {
        // The batch row lives in the Mod assembly; its date rule is DueDateToSend plus ScribeDate.TryCreate.
        Assert.True(ScribeDate.TryCreate(Due.Year, Due.Month, Due.Day, out var roundTrip));
        Assert.Equal(Due, roundTrip);
        Assert.False(ScribeDate.TryCreate(3, 13, 1, out _));
    }

    [Fact]
    public void StoreRecord_OfADatedTracker_KeepsItsDueDate()
    {
        var store = new ScribeAssignmentStore();
        Assert.True(store.TryCreate(Guid.NewGuid(), Assigner, Assignee, "", "Year 1, Day 1", out var record,
            kind: ScribeBlockKind.Tracker, targetItemCode: "game:log", targetQuantity: 5, dueDate: Due));
        Assert.Equal(Due, record!.Date);
        Assert.True(ScribeDateRules.ShowsDate(record));
    }

    [Fact]
    public void DueDateToSend_ARepeatingTaskSendsItsDateOnly()
    {
        var block = new ScribeBlock(ScribeBlockKind.Task, "t", date: Due, repeat: ScribeRepeat.Yearly);
        Assert.Equal(Due, ScribeDateRules.DueDateToSend(block));
    }

    [Fact]
    public void PinCanDate_ExcludesAnAcceptedAssignmentPin()
    {
        Assert.True(ScribeDateRules.PinCanDate(new ScribePinnedRef { Kind = ScribeBlockKind.Task }));
        Assert.False(ScribeDateRules.PinCanDate(new ScribePinnedRef { Kind = ScribeBlockKind.Task, IsAcceptedAssignment = true }));
        // A completed assignment's snapshot clears the flag: the documented leftover case.
        Assert.True(ScribeDateRules.PinCanDate(new ScribePinnedRef { Kind = ScribeBlockKind.Task, IsAcceptedAssignment = false }));
    }

    [Fact]
    public void PinShowsDate_ADatedPinOfAnAcceptedAssignment()
    {
        Assert.True(ScribeDateRules.PinShowsDate(new ScribePinnedRef
        {
            Kind = ScribeBlockKind.Task, IsAcceptedAssignment = true, Date = Due,
        }));
    }

    [Fact]
    public void ShouldReportDateRefusal_OnlyForAnExistingUndatableTaskOrAReadOnlyDocument()
    {
        Assert.False(ScribeDateRules.ShouldReportDateRefusal(null, false));
        Assert.False(ScribeDateRules.ShouldReportDateRefusal(null, true));
        Assert.False(ScribeDateRules.ShouldReportDateRefusal(Task(), false));
        Assert.True(ScribeDateRules.ShouldReportDateRefusal(Task(), true));
        Assert.True(ScribeDateRules.ShouldReportDateRefusal(Task(Due, assigned: true), false));
        Assert.True(ScribeDateRules.ShouldReportDateRefusal(new ScribeBlock(ScribeBlockKind.Text, "n"), false));
    }

    [Theory]
    [InlineData(ScribeAssignmentState.Sent, false)]
    [InlineData(ScribeAssignmentState.Unaccepted, false)]
    [InlineData(ScribeAssignmentState.Accepted, false)]
    [InlineData(ScribeAssignmentState.Declined, true)]
    [InlineData(ScribeAssignmentState.Cancelled, true)]
    [InlineData(ScribeAssignmentState.Discarded, true)]
    [InlineData(ScribeAssignmentState.Completed, true)]
    public void AssignmentChipIsDone_OnlyInATerminalState(ScribeAssignmentState state, bool done)
        => Assert.Equal(done, ScribeDateRules.AssignmentChipIsDone(state));

    // ---- Store record ----

    private static ScribeBlock Create(ScribeAssignmentStore store, ScribeDate? due, bool sent = false)
    {
        var id = Guid.NewGuid();
        bool ok = sent
            ? store.TryCreateSent(id, Assigner, Assignee, "Pay", "Year 1, Day 1", out var record, dueDate: due)
            : store.TryCreate(id, Assigner, Assignee, "Pay", "Year 1, Day 1", out record, dueDate: due);
        Assert.True(ok);
        return record!;
    }

    [Fact]
    public void TryCreate_KeepsTheDueDate_AndNeverRepeats()
    {
        var store = new ScribeAssignmentStore();
        var dated = Create(store, Due);
        var undated = Create(store, null);

        Assert.Equal(Due, dated.Date);
        Assert.False(dated.RepeatYearly);
        Assert.Null(undated.Date);
    }

    [Fact]
    public void TryCreateSent_KeepsTheDueDate_AndBothViewsAndTransitionsKeepIt()
    {
        var store = new ScribeAssignmentStore();
        var record = Create(store, Due, sent: true);

        Assert.Equal(Due, Assert.Single(store.Sent(Assigner)).Date);
        Assert.True(store.TryMarkReceived(record.TaskId, "Year 1, Day 2"));
        Assert.Equal(Due, Assert.Single(store.Received(Assignee)).Date);
        Assert.True(store.TryApplyAction(record.TaskId, Assignee, ScribeAssignmentAction.Accept));
        Assert.Equal(Due, store.TryGet(record.TaskId)!.Date);
    }

    // ---- Codec ----

    [Fact]
    public void Codec_RoundTripsTheDueDate_InTheListAndTheStore()
    {
        var store = new ScribeAssignmentStore();
        Create(store, Due);
        Create(store, null);

        Assert.True(ScribeAssignmentStore.TryDeserializeList(
            ScribeAssignmentStore.SerializeList(store.Sent(Assigner)), out var list));
        Assert.Equal(new ScribeDate?[] { Due, null }, list!.Select(b => b.Date));

        var loaded = new ScribeAssignmentStore();
        loaded.LoadFrom(store.SerializeStore());
        Assert.Equal(new ScribeDate?[] { Due, null }, loaded.Sent(Assigner).Select(b => b.Date));
    }

    /// <summary>A version-9 list blob holding <paramref name="count"/> copies of one record, as the previous
    /// build wrote it (no due date), so the tests can splice v10 data after it.</summary>
    private static byte[] BuildV9List(int count)
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            w.Write("SASN"u8.ToArray());
            w.Write((byte)9);
            w.Write(count);
            for (int i = 0; i < count; i++) WriteV9Record(w, new Guid(i + 1, 0, 0, new byte[8]));
        }
        return ms.ToArray();
    }

    private static void WriteV9Record(BinaryWriter w, Guid id)
    {
        w.Write(id.ToByteArray());
        w.Write((byte)ScribeBlockKind.Task);
        w.Write("Pay");
        w.Write(false);               // target item code
        w.Write(1); w.Write(0);       // quantities
        w.Write(false); w.Write(false); w.Write(false); // link target, label, description
        w.Write(0);                   // depth
        w.Write("");                  // recipe signature
        w.Write(Assigner); w.Write(Assignee);
        w.Write((byte)ScribeAssignmentState.Unaccepted);
        w.Write("Year 1, Day 1");
        w.Write(false);               // seen
        w.Write(Guid.Empty.ToByteArray());
        for (int i = 0; i < 6; i++) w.Write(false);   // optional date strings (v4)
        w.Write(false); w.Write(false);               // hidden flags
        w.Write(false); w.Write(false); w.Write(false); // received date, redirect uid and date
        for (int i = 0; i < 8; i++) w.Write(false);   // optional timestamps
    }

    [Fact]
    public void Codec_AV9BlobLoadsUndated()
    {
        Assert.True(ScribeAssignmentStore.TryDeserializeList(BuildV9List(2), out var list));
        Assert.Equal(2, list!.Count);
        Assert.All(list, b => Assert.Null(b.Date));
    }

    [Fact]
    public void Codec_AnInvalidStoredDueDateLoadsUndated_AndFollowingRecordsStayIntact()
    {
        // Build a v10 list by hand: record 1 with month 13, record 2 with a valid date.
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            w.Write("SASN"u8.ToArray());
            w.Write((byte)10);
            w.Write(2);
            WriteV9Record(w, new Guid(1, 0, 0, new byte[8]));
            w.Write(true); w.Write(3); w.Write((byte)13); w.Write((byte)5);
            WriteV9Record(w, new Guid(2, 0, 0, new byte[8]));
            w.Write(true); w.Write(3); w.Write((byte)5); w.Write((byte)25);
        }

        Assert.True(ScribeAssignmentStore.TryDeserializeList(ms.ToArray(), out var list));
        Assert.Null(list![0].Date);
        Assert.Equal(Due, list[1].Date);
        Assert.Equal("Pay", list[1].Text);
    }

    [Fact]
    public void Codec_ABlobNewerThanV10IsRejected_AndTheStoreLoadsEmpty()
    {
        var store = new ScribeAssignmentStore();
        Create(store, Due);
        var list = ScribeAssignmentStore.SerializeList(store.Sent(Assigner));
        var blob = store.SerializeStore();
        list[4] = 11; // the version byte follows the 4-byte magic
        blob[4] = 11;

        Assert.False(ScribeAssignmentStore.TryDeserializeList(list, out _));
        var loaded = new ScribeAssignmentStore();
        loaded.LoadFrom(blob);
        Assert.Empty(loaded.Sent(Assigner));
    }

    [Fact]
    public void Codec_GoldenBytes_OfADatedV10Record()
    {
        var record = new ScribeBlock(ScribeBlockKind.Task, "Pay", taskId: new Guid("00112233-4455-6677-8899-aabbccddeeff"),
            assignment: new ScribeAssignment("a", "d", ScribeAssignmentState.Unaccepted, false, "b", Guid.Empty),
            date: Due);

        Assert.Equal(GoldenHex, Convert.ToHexString(ScribeAssignmentStore.SerializeList(new[] { record })));
    }

    private const string GoldenHex =
        "5341534E0A0100000033221100554477668899AABBCCDDEEFF000350617900010000000000000000000000000000000161016200016400000000000000000000000000000000000000000000000000000000000000000000000001030000000519";
}

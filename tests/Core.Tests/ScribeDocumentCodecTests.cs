using Scribe.Core;

namespace Scribe.Core.Tests;

// Tests for serializing a document to bytes and back.
// The same codec is used for both world persistence and network sync,
// so the round-trip must be exact and malformed input must fail safely.
public class ScribeDocumentCodecTests
{
    [Fact]
    public void RoundTrip_PreservesBlockOrderKindsTextAndDoneFlags()
    {
        var original = new ScribeDocument();
        original.AddTask("Find copper");
        original.AddTextSection("Tin is rarer than copper.");
        original.AddTask("Find tin");
        original.AddTask("Build a forge");
        original.ToggleTask(3); // mark "Build a forge" done

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(
            original.Blocks.Select(b => (b.Kind, b.Text, b.Done, b.Depth)),
            restored!.Blocks.Select(b => (b.Kind, b.Text, b.Done, b.Depth)));
    }

    [Fact]
    public void RoundTrip_PreservesAssignedToUid()
    {
        var original = new ScribeDocument();
        original.AddTask("Find copper");
        original.AddTask("Find tin");
        original.Blocks[1].AssignedToUid = "player-1234";

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Null(restored!.Blocks[0].AssignedToUid);
        Assert.Equal("player-1234", restored.Blocks[1].AssignedToUid);
    }

    [Fact]
    public void RoundTrip_PreservesTrackerAndLinkFields()
    {
        var original = new ScribeDocument();
        original.AddTracker("game:ingot-copper", 8);
        original.SetTrackerCurrentQuantity(original.Blocks[0].TaskId, 3);
        original.AddLink("game:ingot-tin");
        original.AddGuideLink("craftinginfo-knapping", "Knapping"); // v7: guide-page link with a label
        original.AddTask("a plain task"); // its tracker/link fields default and must round-trip too

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);

        var tracker = restored!.Blocks[0];
        Assert.Equal(ScribeBlockKind.Tracker, tracker.Kind);
        Assert.Equal("game:ingot-copper", tracker.TargetItemCode);
        Assert.Equal(8, tracker.TargetQuantity);
        Assert.Equal(3, tracker.CurrentQuantity);
        Assert.Null(tracker.LinkTarget);
        Assert.Null(tracker.LinkLabel);

        var link = restored.Blocks[1];
        Assert.Equal(ScribeBlockKind.Link, link.Kind);
        Assert.Equal("game:ingot-tin", link.LinkTarget);
        Assert.Null(link.TargetItemCode);
        Assert.Null(link.LinkLabel); // an item Link resolves its name live — no stored label

        var guideLink = restored.Blocks[2];
        Assert.Equal(ScribeBlockKind.Link, guideLink.Kind);
        Assert.Equal("page:craftinginfo-knapping", guideLink.LinkTarget);
        Assert.Equal("Knapping", guideLink.LinkLabel); // v7: guide-page label persists
        Assert.Null(guideLink.TargetItemCode);

        var task = restored.Blocks[3];
        Assert.Equal(ScribeBlockKind.Task, task.Kind);
        Assert.Null(task.TargetItemCode);
        Assert.Equal(1, task.TargetQuantity); // default
        Assert.Equal(0, task.CurrentQuantity);
        Assert.Null(task.LinkTarget);
        Assert.Null(task.LinkLabel);
    }

    [Fact]
    public void RoundTrip_PreservesQuestLinkLabelAndDescription()
    {
        var original = new ScribeDocument();
        original.AddQuestLink(ScribeQuestSource.VsQuest, "vsquest:quest-freeghost", "Free the Ghost", "Plant 8 flowers nearby.");
        original.AddGuideLink("craftinginfo-knapping", "Knapping"); // v11 field must default null for other kinds

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);

        var questLink = restored!.Blocks[0];
        Assert.Equal(ScribeBlockKind.Link, questLink.Kind);
        Assert.Equal("quest:vsquest/vsquest:quest-freeghost", questLink.LinkTarget);
        Assert.Equal("Free the Ghost", questLink.LinkLabel);
        Assert.Equal("Plant 8 flowers nearby.", questLink.LinkDescription);

        var guideLink = restored.Blocks[1];
        Assert.Null(guideLink.LinkDescription); // v11 field is quest-only; absent elsewhere
    }

    [Fact]
    public void RoundTrip_PreservesExtraInfo()
    {
        var original = new ScribeDocument();
        original.AddTask("Check the notice board");
        original.Blocks[0].ExtraInfo = "posted by NoticeBoard, 2026-09-12";
        original.AddTask("No extra info here"); // must default null, independent of the first block

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("posted by NoticeBoard, 2026-09-12", restored!.Blocks[0].ExtraInfo);
        Assert.Null(restored.Blocks[1].ExtraInfo);
    }

    [Fact]
    public void TryDeserialize_V11Bytes_Succeeds_AndDefaultsExtraInfoNull()
    {
        // v11 lacks ExtraInfo; a hand-built v11 blob must still read, with ExtraInfo null.
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)11);
            w.Write(docId.ToByteArray());
            w.Write(1); // blockCount
            w.Write(taskId.ToByteArray());
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("Existing v11 task");
            // v6 Tracker/Link fields:
            w.Write(false); // hasTargetItemCode
            w.Write(1);     // targetQuantity
            w.Write(0);     // currentQuantity
            w.Write(false); // hasLinkTarget
            // v7 LinkLabel:
            w.Write(false); // hasLinkLabel
            // v8 RecipeSignature:
            w.Write("");
            // v9 assignment:
            w.Write(false); // hasAssignment
            // v11 LinkDescription:
            w.Write(false); // hasLinkDescription
            // v11 has NO ExtraInfo field here — that's the point.
            w.Write("V11 Notes"); // title
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("V11 Notes", restored!.Title);
        Assert.Null(restored.Blocks[0].ExtraInfo);
        Assert.Null(restored.Blocks[0].Date); // v14 field — defaulted for a v11 blob
    }

    [Fact]
    public void TryDeserialize_V12Bytes_Succeeds_AndDefaultsAssignedTimestampNull()
    {
        // v12 lacks the v13 assigned timestamp; a hand-built v12 assigned block must still read, with AssignedTimestamp null.
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)12);
            w.Write(docId.ToByteArray());
            w.Write(1);
            w.Write(taskId.ToByteArray());
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("Existing v12 assigned task");
            w.Write(false); // hasTargetItemCode
            w.Write(1);
            w.Write(0);
            w.Write(false); // hasLinkTarget
            w.Write(false); // hasLinkLabel
            w.Write("");    // RecipeSignature
            w.Write(true);  // hasAssignment
            w.Write("assigner-uid");
            w.Write((byte)ScribeAssignmentState.Unaccepted);
            w.Write("Year 1, Day 1");
            w.Write(false); // Seen
            w.Write("target-uid");
            w.Write(false); // hasLinkDescription
            w.Write(false); // hasExtraInfo — v12 ends here, no assigned timestamp
            w.Write("V12 Notes");
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        var assignment = restored!.Blocks[0].Assignment;
        Assert.NotNull(assignment);
        Assert.Equal("Year 1, Day 1", assignment!.AssignedDate);
        Assert.Null(assignment.AssignedTimestamp);
        Assert.Null(restored.Blocks[0].Date); // v14 field — defaulted for a v12 blob
    }

    [Fact]
    public void TryDeserialize_NewerThanCurrentVersion_FailsSafely()
    {
        var original = new ScribeDocument();
        original.AddTask("anything");
        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bytes[4] = 16;

        Assert.False(ScribeDocumentCodec.TryDeserialize(bytes, out var restored));
        Assert.Null(restored);
    }

    [Fact]
    public void RoundTrip_PreservesDocIdAndTaskIds()
    {
        var original = new ScribeDocument();
        original.AddTask("Find copper");
        original.AddTextSection("Tin is rarer than copper.");
        original.AddTask("Find tin");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(original.DocId, restored!.DocId);
        Assert.Equal(
            original.Blocks.Select(b => b.TaskId),
            restored.Blocks.Select(b => b.TaskId));
    }

    [Fact]
    public void TaskIds_AreStableAcrossMutations()
    {
        // Reordering, inserting, deleting other blocks, and editing text must not change the
        // surviving blocks' ids (an external pin references a task by (DocId, TaskId)).
        var doc = new ScribeDocument();
        doc.AddTask("A");
        doc.AddTask("B");
        doc.AddTask("C");
        var idA = doc.Blocks[0].TaskId;
        var idB = doc.Blocks[1].TaskId;
        var idC = doc.Blocks[2].TaskId;
        var docId = doc.DocId;

        doc.MoveBlock(0, 2);          // A to the end
        doc.InsertTask(0, "D");       // new block at the front
        doc.SetBlockText(1, "B-edited");
        doc.ToggleTask(1);
        doc.DeleteBlock(doc.Blocks.Count - 1); // delete whatever is last now

        // DocId unchanged; the surviving originals keep their ids; the insert got a distinct one.
        Assert.Equal(docId, doc.DocId);
        var survivingIds = doc.Blocks.Select(b => b.TaskId).ToList();
        Assert.Contains(idB, survivingIds);
        Assert.Contains(idC, survivingIds);
        var inserted = doc.Blocks.Single(b => b.Text == "D");
        Assert.NotEqual(idA, inserted.TaskId);
        Assert.NotEqual(idB, inserted.TaskId);
        Assert.NotEqual(idC, inserted.TaskId);
        // No duplicate ids anywhere.
        Assert.Equal(survivingIds.Count, survivingIds.Distinct().Count());
    }

    [Fact]
    public void TryDeserialize_V3Bytes_FailsSafely()
    {
        // v3 is older than MinVersion (5), so it is not accepted. Hand-build a valid
        // v3 payload and confirm it is rejected rather than misread.
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms))
        {
            w.Write("SCRB"u8.ToArray());
            w.Write((byte)3);
            w.Write(1); // blockCount
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // pinned
            w.Write(false); // hasAssignedToUid
            w.Write("Find copper");
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void TryDeserialize_V5Bytes_Succeeds_AndDefaultsTrackerLinkFields()
    {
        // v5 is the oldest accepted version (MinVersion) and must stay readable: Tracker/Link fields default (ApplyPreV6Defaults) and the legacy pinned list is empty.
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)5);
            w.Write(Guid.NewGuid().ToByteArray()); // DocId
            w.Write(1); // blockCount
            w.Write(Guid.NewGuid().ToByteArray()); // TaskId
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("Find copper");
            // v5 has NO Tracker/Link per-block fields here — that's the point.
            w.Write("Old Notes"); // title (v5 has it)
        }
        byte[] v5Bytes = ms.ToArray();

        bool ok = ScribeDocumentCodec.TryDeserialize(v5Bytes, out ScribeDocument? restored, out var legacyPinned);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("Old Notes", restored!.Title);
        var block = restored.Blocks[0];
        Assert.Equal("Find copper", block.Text);
        Assert.Null(block.TargetItemCode);
        Assert.Equal(1, block.TargetQuantity); // defaulted (≥1 invariant)
        Assert.Equal(0, block.CurrentQuantity);
        Assert.Null(block.LinkTarget);
        Assert.Null(block.LinkLabel); // v7 field — defaulted for a v5 blob
        Assert.Equal("", block.RecipeSignature); // v8 field — defaulted for a v5 blob
        Assert.Empty(legacyPinned);
        Assert.Null(block.Date); // v14 field — defaulted for a v5 blob
    }

    [Fact]
    public void TryDeserialize_V6Bytes_Succeeds_AndDefaultsLinkLabel()
    {
        // v6 lacks LinkLabel; Tracker/Link fields round-trip and LinkLabel defaults null.
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)6);
            w.Write(docId.ToByteArray());
            w.Write(1); // blockCount
            w.Write(taskId.ToByteArray());
            w.Write((byte)ScribeBlockKind.Link);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("");    // text (Link carries empty text)
            // v6 Tracker/Link fields:
            w.Write(false); // hasTargetItemCode
            w.Write(1);     // targetQuantity
            w.Write(0);     // currentQuantity
            w.Write(true);  // hasLinkTarget
            w.Write("game:ingot-tin"); // linkTarget
            // v6 has NO LinkLabel field here — that's the point.
            w.Write("V6 Notes"); // title
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("V6 Notes", restored!.Title);
        var link = restored.Blocks[0];
        Assert.Equal(ScribeBlockKind.Link, link.Kind);
        Assert.Equal("game:ingot-tin", link.LinkTarget);
        Assert.Null(link.LinkLabel); // v7 field — defaulted for a v6 blob
        Assert.Equal("", link.RecipeSignature); // v8 field — defaulted for a v6 blob
        Assert.Null(link.Date); // v14 field — defaulted for a v6 blob
    }

    [Fact]
    public void TryDeserialize_V7Bytes_Succeeds_AndDefaultsRecipeSignature()
    {
        // v7 lacks RecipeSignature; v7 fields round-trip and RecipeSignature defaults empty.
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)7);
            w.Write(docId.ToByteArray());
            w.Write(1); // blockCount
            w.Write(taskId.ToByteArray());
            w.Write((byte)ScribeBlockKind.Link);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("");    // text (Link carries empty text)
            // v6 Tracker/Link fields:
            w.Write(false); // hasTargetItemCode
            w.Write(1);     // targetQuantity
            w.Write(0);     // currentQuantity
            w.Write(true);  // hasLinkTarget
            w.Write("page:craftinginfo-knapping"); // linkTarget
            // v7 LinkLabel:
            w.Write(true);  // hasLinkLabel
            w.Write("Knapping");
            // v7 has NO RecipeSignature field here — that's the point.
            w.Write("V7 Notes"); // title
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("V7 Notes", restored!.Title);
        var link = restored.Blocks[0];
        Assert.Equal(ScribeBlockKind.Link, link.Kind);
        Assert.Equal("page:craftinginfo-knapping", link.LinkTarget);
        Assert.Equal("Knapping", link.LinkLabel);
        Assert.Equal("", link.RecipeSignature); // v8 field — defaulted for a v7 blob
        Assert.Null(link.Date); // v14 field — defaulted for a v7 blob
    }

    [Fact]
    public void TryDeserialize_V4Bytes_FailsSafely()
    {
        // v4 is below MinVersion (5); a well-formed v4 payload must be rejected, not misread.
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write((byte)4);
            w.Write(Guid.NewGuid().ToByteArray()); // DocId
            w.Write(1); // blockCount
            w.Write(Guid.NewGuid().ToByteArray()); // TaskId
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0);     // depth
            w.Write(false); // hasAssignedToUid
            w.Write("Find copper");
            // no title field — v4 ends here
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void RoundTrip_EmptyDocument()
    {
        var original = new ScribeDocument();

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Empty(restored!.Blocks);
    }

    [Fact]
    public void TryDeserialize_EmptyBytes_FailsSafely()
    {
        bool ok = ScribeDocumentCodec.TryDeserialize(Array.Empty<byte>(), out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void TryDeserialize_UnsupportedOlderVersionBytes_FailsSafely()
    {
        // The reader accepts [MinVersion, Version]; a v2-shaped payload must be rejected, not misread as v5+.
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms))
        {
            w.Write("SCRB"u8.ToArray());
            w.Write((byte)2);
            w.Write(1); // blockCount
            w.Write((byte)ScribeBlockKind.Task);
            w.Write(false); // done
            w.Write(0); // depth
            w.Write("Old-format task"); // text
        }

        bool ok = ScribeDocumentCodec.TryDeserialize(ms.ToArray(), out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void TryDeserialize_MalformedBytes_FailsSafely()
    {
        var garbage = new byte[] { 0x01, 0x02, 0x03, 0xFF, 0x7A };

        bool ok = ScribeDocumentCodec.TryDeserialize(garbage, out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void TryDeserialize_AtBlockCountCap_Succeeds()
    {
        var original = new ScribeDocument();
        for (int i = 0; i < ScribeDocumentCodec.MaxBlocks; i++) original.AddTask($"task {i}");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(ScribeDocumentCodec.MaxBlocks, restored!.Blocks.Count);
    }

    [Fact]
    public void TryDeserialize_OverBlockCountCap_FailsSafely()
    {
        // Serialize is uncapped (it trusts an in-memory document); a payload over MaxBlocks can only
        // arrive from a hostile/buggy client, so the read path must reject it.
        var original = new ScribeDocument();
        for (int i = 0; i < ScribeDocumentCodec.MaxBlocks + 1; i++) original.AddTask($"task {i}");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.False(ok);
        Assert.Null(restored);
    }

    [Fact]
    public void TryDeserialize_AtTextLengthCap_Succeeds()
    {
        // The hard MaxTextLength cap applies to freeform Text sections (Task blocks clip instead).
        var original = new ScribeDocument();
        original.AddTextSection(new string('a', ScribeDocumentCodec.MaxTextLength));

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(ScribeDocumentCodec.MaxTextLength, restored!.Blocks[0].Text.Length);
    }

    [Fact]
    public void TryDeserialize_OverTextLengthCap_IsClippedNotRejected()
    {
        // An over-long note CLIPS to MaxTextLength rather than rejecting the document; following blocks survive.
        var original = new ScribeDocument();
        original.AddTextSection(new string('a', ScribeDocumentCodec.MaxTextLength + 500));
        original.AddTask("survivor");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(2, restored!.Blocks.Count);
        Assert.Equal(ScribeDocumentCodec.MaxTextLength, restored.Blocks[0].Text.Length);
        Assert.Equal("survivor", restored.Blocks[1].Text);
    }

    [Fact]
    public void TryDeserialize_TaskTextAtTaskCap_IsPreserved()
    {
        var original = new ScribeDocument();
        original.AddTask(new string('a', ScribeDocumentCodec.MaxTaskTextLength));

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.Equal(ScribeDocumentCodec.MaxTaskTextLength, restored!.Blocks[0].Text.Length);
    }

    [Fact]
    public void TryDeserialize_OverLongTaskText_IsClippedNotRejected()
    {
        // An over-long Task block CLIPS to MaxTaskTextLength instead of rejecting the whole payload,
        // and the rest of the document survives.
        var original = new ScribeDocument();
        original.AddTask(new string('a', ScribeDocumentCodec.MaxTaskTextLength + 500));
        original.AddTask("survivor");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(2, restored!.Blocks.Count);
        Assert.Equal(ScribeDocumentCodec.MaxTaskTextLength, restored.Blocks[0].Text.Length);
        Assert.Equal("survivor", restored.Blocks[1].Text);
    }

    [Fact]
    public void TryDeserialize_LongTextSection_IsNotClippedToTaskCap()
    {
        // A freeform Text section between the task cap and the hard cap is kept in full — the task clip
        // must not bleed onto Text blocks.
        var original = new ScribeDocument();
        original.AddTextSection(new string('a', ScribeDocumentCodec.MaxTaskTextLength + 500));

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.Equal(ScribeDocumentCodec.MaxTaskTextLength + 500, restored!.Blocks[0].Text.Length);
    }

    [Fact]
    public void Serialize_Deserialize_Title_RoundTrips()
    {
        var original = new ScribeDocument();
        original.Title = "Stone Age Notes";
        original.AddTask("Find flint");

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal("Stone Age Notes", restored!.Title);
    }

    [Fact]
    public void TryDeserialize_CurrentVersion_WhitespaceTitle_SuppliesDefaultTitle()
    {
        // A whitespace-only title must deserialize to the default title.
        var original = new ScribeDocument();
        original.Title = "   "; // whitespace — normalize-on-blur should prevent this, codec clips as backstop

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        bool ok = ScribeDocumentCodec.TryDeserialize(bytes, out ScribeDocument? restored);

        Assert.True(ok);
        Assert.NotNull(restored);
        Assert.Equal(ScribeDocument.DefaultTitle, restored!.Title);
    }

    [Fact]
    public void RoundTrip_PreservesDateAndRepeatYearly()
    {
        var original = new ScribeDocument();
        original.AddTask("Harvest festival");
        original.AddTask("Undated");
        original.AddTextSection("A dated note");
        original.Blocks[0].Date = ScribeDate.Create(3, 5, 25);
        original.Blocks[0].Repeat = ScribeRepeat.Yearly;
        original.Blocks[2].Date = ScribeDate.Create(1, 12, 1);

        byte[] bytes = ScribeDocumentCodec.Serialize(original);
        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var restored));

        Assert.Equal(ScribeDate.Create(3, 5, 25), restored!.Blocks[0].Date);
        Assert.True(restored.Blocks[0].RepeatYearly);
        Assert.Null(restored.Blocks[1].Date);
        Assert.False(restored.Blocks[1].RepeatYearly);
        Assert.Equal(ScribeDate.Create(1, 12, 1), restored.Blocks[2].Date);
        Assert.False(restored.Blocks[2].RepeatYearly);
    }

    /// <summary>Writes a one-Task v13 document whose block layout ends at the v13 assigned timestamp, then
    /// optionally the v14 date field. Used for the v13 older-blob test and the invalid-date tests.</summary>
    private static byte[] BuildSingleTaskBlob(byte version, Action<BinaryWriter>? writeV14Fields, string text = "Task")
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write(new byte[] { (byte)'S', (byte)'C', (byte)'R', (byte)'B' });
            w.Write(version);
            w.Write(Guid.NewGuid().ToByteArray());
            w.Write(2); // blockCount
            for (int i = 0; i < 2; i++)
            {
                w.Write(Guid.NewGuid().ToByteArray());
                w.Write((byte)ScribeBlockKind.Task);
                w.Write(false); // done
                w.Write(0);     // depth
                w.Write(false); // hasAssignedToUid
                w.Write(i == 0 ? text : "Second");
                w.Write(false); // hasTargetItemCode
                w.Write(1);
                w.Write(0);
                w.Write(false); // hasLinkTarget
                w.Write(false); // hasLinkLabel
                w.Write("");    // RecipeSignature
                w.Write(false); // hasAssignment
                w.Write(false); // hasLinkDescription
                w.Write(false); // hasExtraInfo
                w.Write(false); // hasAssignedTimestamp — v13 ends here
                if (i == 0) writeV14Fields?.Invoke(w);
                else if (version >= 14) w.Write(false); // second block: undated
            }
            w.Write("Blob Notes");
        }
        return ms.ToArray();
    }

    [Fact]
    public void TryDeserialize_V13Bytes_Succeeds_AndDefaultsDateNull()
    {
        byte[] bytes = BuildSingleTaskBlob(13, writeV14Fields: null, text: "Existing v13 task");

        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var restored));
        Assert.Equal("Existing v13 task", restored!.Blocks[0].Text);
        Assert.Null(restored.Blocks[0].Date);
        Assert.False(restored.Blocks[0].RepeatYearly);
        Assert.Equal("Blob Notes", restored.Title);
        Assert.True(ScribeDocumentCodec.IsPriorVersion(bytes));
    }

    [Theory]
    [InlineData(3, 13, 1)]  // month past 12
    [InlineData(3, 0, 1)]   // month 0
    [InlineData(3, 5, 0)]   // day 0
    [InlineData(0, 5, 1)]   // year 0
    [InlineData(ScribeDate.MaxYear + 1, 5, 1)] // year past the cap
    [InlineData(int.MaxValue, 5, 1)]
    public void TryDeserialize_InvalidStoredDate_LoadsUndated_AndKeepsTheRestOfTheDocument(int year, int month, int day)
    {
        byte[] bytes = BuildSingleTaskBlob(14, w =>
        {
            w.Write(true); // hasDate
            w.Write(year);
            w.Write((byte)month);
            w.Write((byte)day);
            w.Write(true); // repeatYearly
        });

        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var restored));
        Assert.Null(restored!.Blocks[0].Date);
        Assert.False(restored.Blocks[0].RepeatYearly);
        Assert.Equal("Second", restored.Blocks[1].Text); // stream stayed aligned
        Assert.Equal("Blob Notes", restored.Title);
    }

    [Fact]
    public void TryDeserialize_DayPastMonthEnd_IsKept()
    {
        byte[] bytes = BuildSingleTaskBlob(14, w =>
        {
            w.Write(true);
            w.Write(3);
            w.Write((byte)5);
            w.Write((byte)25);
            w.Write(false);
        });

        Assert.True(ScribeDocumentCodec.TryDeserialize(bytes, out var restored));
        Assert.Equal(ScribeDate.Create(3, 5, 25), restored!.Blocks[0].Date);
    }
}

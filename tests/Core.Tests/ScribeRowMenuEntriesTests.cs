using Scribe.Core;
using static Scribe.Core.ScribeRowMenuAction;

namespace Scribe.Core.Tests;

// Tests for which actions a document row's context menu offers (task-row-context-menu spec).
public class ScribeRowMenuEntriesTests
{
    [Fact]
    public void Read_Editable_OffersEditPinAndDelete()
    {
        Assert.Equal(new[] { Edit, Pin, ToggleIndent, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: false, pinLive: true, isPinned: false));
    }

    [Fact]
    public void Read_Editable_PinnedRowOffersUnpin()
    {
        Assert.Equal(new[] { Edit, Unpin, ToggleIndent, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: false, pinLive: true, isPinned: true));
    }

    [Fact]
    public void Read_ReadOnlyTablet_OffersOnlyPin()
    {
        Assert.Equal(new[] { Pin },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: true, pinLive: true, isPinned: false));
        Assert.Equal(new[] { Unpin },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: true, pinLive: true, isPinned: true));
    }

    [Fact]
    public void Read_ReadOnlyWithoutLivePin_OffersNothing()
    {
        Assert.Empty(ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: true, pinLive: false, isPinned: false));
    }

    [Fact]
    public void Read_EditableWithoutLivePin_OmitsPin()
    {
        Assert.Equal(new[] { Edit, ToggleIndent, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: false, pinLive: false, isPinned: false));
    }

    [Fact]
    public void Read_EditableWithoutLivePin_OffersEditDateGroupAndDelete_NeverPin()
    {
        Assert.Equal(new[] { Edit, ToggleIndent, AddDate, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: false, pinLive: false, isPinned: false, canDate: true));
        Assert.Equal(new[] { Edit, ToggleIndent, ChangeDate, ClearDate, Repeat, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.Read, readOnly: false, pinLive: false, isPinned: false, canDate: true, hasDate: true));
    }

    [Theory]
    [InlineData(false, new[] { Pin, ToggleIndent, Delete })]
    [InlineData(true, new[] { Unpin, ToggleIndent, Delete })]
    public void Editor_OffersPinOrUnpinToggleIndentAndDelete_NeverEdit(bool isPinned, ScribeRowMenuAction[] expected)
    {
        Assert.Equal(expected,
            ScribeRowMenuEntries.For(ScribeRowMenuView.Editor, readOnly: false, pinLive: true, isPinned: isPinned));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PinTab_OffersUnpinToggleIndentAndDelete(bool isPinned)
    {
        Assert.Equal(new[] { Unpin, ToggleIndent, Delete },
            ScribeRowMenuEntries.For(ScribeRowMenuView.PinTab, readOnly: false, pinLive: true, isPinned: isPinned));
    }
}

// Toggle indent flips one row's depth (task-subtasks spec).
public class ScribeToggleDepthTests
{
    private static ScribeDocument Doc(params ScribeBlock[] blocks)
    {
        var doc = new ScribeDocument();
        doc.ReplaceBlocks(blocks);
        return doc;
    }

    [Fact]
    public void TryToggleDepth_FlipsOnlyThatRow_AndFlipsBack()
    {
        var a = new ScribeBlock(ScribeBlockKind.Task, "A");
        var b = new ScribeBlock(ScribeBlockKind.Task, "B");
        var doc = Doc(a, b);

        Assert.True(doc.TryToggleDepth(b.TaskId));
        Assert.Equal(new[] { 0, 1 }, doc.Blocks.Select(x => x.Depth));
        Assert.True(doc.TryToggleDepth(b.TaskId));
        Assert.Equal(new[] { 0, 0 }, doc.Blocks.Select(x => x.Depth));
    }

    [Fact]
    public void TryToggleDepth_OnAParent_LeavesItsSubtasksAtDepthOne()
    {
        var parent = new ScribeBlock(ScribeBlockKind.Task, "P");
        var doc = Doc(new ScribeBlock(ScribeBlockKind.Task, "A"), parent,
            new ScribeBlock(ScribeBlockKind.Task, "K1", depth: 1), new ScribeBlock(ScribeBlockKind.Task, "K2", depth: 1));

        Assert.True(doc.TryToggleDepth(parent.TaskId));
        Assert.Equal(new[] { 0, 1, 1, 1 }, doc.Blocks.Select(x => x.Depth));
    }

    [Fact]
    public void TryToggleDepth_OnANote_Flips_AndAnUnknownIdChangesNothing()
    {
        var note = new ScribeBlock(ScribeBlockKind.Text, "n");
        var doc = Doc(note);

        Assert.False(doc.TryToggleDepth(Guid.NewGuid()));
        Assert.Equal(0, note.Depth);
        Assert.True(doc.TryToggleDepth(note.TaskId));
        Assert.Equal(1, note.Depth);
    }
}

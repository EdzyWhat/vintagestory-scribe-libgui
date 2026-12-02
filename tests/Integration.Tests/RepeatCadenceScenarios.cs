using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Integration.Tests;

/// <summary>
/// Repeat cadences against the real server paths: completing a repeating task creates the next instance under each
/// completion policy, the player's pin follows it, and the set-repeat operation validates what it is given.
/// </summary>
public class RepeatCadenceScenarios : AtlasScenarioBase
{
    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    private static readonly ScribeDate Past = ScribeDate.Create(1, 1, 1);

    /// <summary>Places a lectern holding a repeating Monthly task dated in the past, a plain task and a note, written
    /// by <paramref name="editor"/>.</summary>
    private async Task<(BlockEntityScribeLectern lectern, Guid docId, Guid taskId, Guid otherId)> Seed(
        ITestPlayer editor, Vintagestory.API.MathTools.BlockPos pos, ScribeRepeat? rule = null)
    {
        World.SetBlock("scribe:scribelectern", pos);
        await World.Ticks(2);
        var lectern = World.BlockEntityAt<BlockEntityScribeLectern>(pos);
        Assert.NotNull(lectern);
        lectern!.OnRightClick(editor.Player, wantEditor: true, quickAdd: false);
        var doc = new ScribeDocument();
        doc.AddTask("Pay the toll");
        doc.AddTask("Other task");
        doc.AddTextSection("A note");
        Assert.True(lectern.ApplyEdit(editor.Player, ScribeDocumentCodec.Serialize(doc)));
        var docId = lectern.Document.DocId;
        var taskId = lectern.Document.Blocks[0].TaskId;
        Mod.SetTaskDateForPlayer(editor.Player, docId, taskId, ScribeDateOperation.SetDate, Past.Year, Past.Month, Past.Day);
        Mod.SetTaskDateForPlayer(editor.Player, docId, taskId, ScribeDateOperation.SetRepeat,
            rule: rule ?? ScribeRepeat.Monthly, useRule: true);
        Assert.Equal(rule ?? ScribeRepeat.Monthly, lectern.Document.FindByTaskId(taskId)!.Repeat);
        return (lectern, docId, taskId, lectern.Document.Blocks[1].TaskId);
    }

    private ScribeBlock? InstanceOf(BlockEntityScribeLectern lectern, Guid completedId) =>
        lectern.Document.Blocks.FirstOrDefault(b => b.TaskId != completedId && b.Text == "Pay the toll");

    private IReadOnlyList<Guid> PinOrder(IServerPlayer player) =>
        Mod.PinStore!.Get(player.PlayerUID).Select(p => p.TaskId).ToList();

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_Keep_MakesTheInstance_AndPinsItDirectlyAfterTheCompletedPin()
    {
        var player = await World.JoinPlayer("Repeat1");
        var (lectern, docId, taskId, otherId) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(player.Player, docId, otherId, pinned: true);
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true);

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);

        var instance = InstanceOf(lectern, taskId);
        Assert.NotNull(instance);
        var completed = lectern.Document.FindByTaskId(taskId)!;
        Assert.True(completed.Done);
        Assert.Null(completed.Repeat);
        Assert.False(instance!.Done);
        Assert.Equal(ScribeRepeat.Monthly, instance.Repeat);
        var shape = ScribeWorldCalendar.Shape(World.Api.World);
        var today = ScribeWorldCalendar.Today(World.Api.World);
        Assert.True(shape.ToOrdinal(instance.Date!.Value) >= shape.ToOrdinal(today));
        Assert.True(shape.ToOrdinal(instance.Date!.Value) > shape.ToOrdinal(Past));

        // The new block sits directly below the completed task (it has no subtasks), and its pin follows the completed pin.
        Assert.Equal(lectern.Document.IndexOf(taskId) + 1, lectern.Document.IndexOf(instance.TaskId));
        var order = PinOrder(player.Player);
        Assert.Equal(new[] { otherId, taskId, instance.TaskId }, order.Take(3));
        Assert.Equal(3, order.Count);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_Delete_RemovesTheTask_AndTheInstancePinTakesItsPlace()
    {
        var player = await World.JoinPlayer("Repeat2");
        var (lectern, docId, taskId, otherId) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(player.Player, docId, otherId, pinned: true);
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true);

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Delete);

        Assert.Null(lectern.Document.FindByTaskId(taskId));
        var instance = InstanceOf(lectern, taskId);
        Assert.NotNull(instance);
        Assert.Equal(new[] { otherId, instance!.TaskId }, PinOrder(player.Player));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_Unpin_AndUnpinSink_FollowThePolicy_AndPinTheInstance()
    {
        var player = await World.JoinPlayer("Repeat3");
        var (lectern, docId, taskId, _) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true);

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.UnpinSink);

        var instance = InstanceOf(lectern, taskId);
        Assert.NotNull(instance);
        Assert.Equal(new[] { instance!.TaskId }, PinOrder(player.Player));
        Assert.True(lectern.Document.FindByTaskId(taskId)!.Done);
        Assert.Equal(taskId, lectern.Document.Blocks[^1].TaskId); // sunk to the bottom
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_Unpinned_MakesTheInstance_ButPinsNothing()
    {
        var player = await World.JoinPlayer("Repeat4");
        var (lectern, docId, taskId, _) = await Seed(player, World.Spawn.Offset(5, 0, 0));

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);

        Assert.NotNull(InstanceOf(lectern, taskId));
        Assert.Empty(PinOrder(player.Player));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_AnotherHoldersPin_IsLeftAlone()
    {
        var player = await World.JoinPlayer("Repeat5");
        var other = await World.JoinPlayer("Repeat5b");
        var (lectern, docId, taskId, _) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        Mod.SetPinForPlayer(other.Player, docId, taskId, pinned: true);

        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);

        var instance = InstanceOf(lectern, taskId);
        Assert.NotNull(instance);
        Assert.Equal(new[] { taskId }, PinOrder(other.Player));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_NonRepeating_AnEndedSeries_AndAnUncheck_MakeNothing()
    {
        var player = await World.JoinPlayer("Repeat6");
        var (lectern, docId, taskId, otherId) = await Seed(player, World.Spawn.Offset(5, 0, 0),
            rule: ScribeRepeat.Monthly);

        Mod.CompleteTaskForPlayer(player.Player, docId, otherId, ScribeCompletionPolicy.Keep);
        Assert.Equal(3, lectern.Document.Blocks.Count);

        var ending = new ScribeRepeatDraft { Unit = ScribeRepeatUnit.Month, End = ScribeRepeatEnd.AfterCount, Count = 1 };
        Assert.True(ending.TryBuild(Past, ScribeWorldCalendar.Shape(World.Api.World), out var oneLeft, out _));
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: oneLeft, useRule: true);
        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);
        Assert.Equal(3, lectern.Document.Blocks.Count);

        // Unchecking and rechecking a completed task whose rule moved on makes nothing either.
        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);
        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);
        Assert.Equal(3, lectern.Document.Blocks.Count);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Complete_WhileAnotherPlayerHoldsTheEditorLock_StillKeepsTheInstance()
    {
        var holder = await World.JoinPlayer("RepeatHold");
        var completer = await World.JoinPlayer("RepeatDone");
        var (lectern, docId, taskId, _) = await Seed(holder, World.Spawn.Offset(5, 0, 0));

        Mod.CompleteTaskForPlayer(completer.Player, docId, taskId, ScribeCompletionPolicy.Keep);

        Assert.NotNull(InstanceOf(lectern, taskId));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetRepeat_ValidatesTheRuleAndTheTask()
    {
        var player = await World.JoinPlayer("Repeat7");
        var (lectern, docId, taskId, otherId) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        var shape = ScribeWorldCalendar.Shape(World.Api.World);

        // An older client's bool still means Yearly, and false clears.
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, repeat: true);
        Assert.Equal(ScribeRepeat.Yearly, lectern.Document.FindByTaskId(taskId)!.Repeat);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, repeat: false);
        Assert.Null(lectern.Document.FindByTaskId(taskId)!.Repeat);

        // A custom rule applies.
        Assert.True(new ScribeRepeatDraft { Unit = ScribeRepeatUnit.Day, Interval = 14, End = ScribeRepeatEnd.AfterCount, Count = 4 }
            .TryBuild(Past, shape, out var custom, out _));
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: custom, useRule: true);
        Assert.Equal(custom, lectern.Document.FindByTaskId(taskId)!.Repeat);

        // An invalid rule and an end date before the task's date are refused.
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: null, useRule: true, ruleValid: false);
        Assert.Equal(custom, lectern.Document.FindByTaskId(taskId)!.Repeat);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetDate, 5, 1, 1);
        var early = new ScribeRepeatDraft { End = ScribeRepeatEnd.OnDate, EndDate = ScribeDate.Create(4, 1, 1) };
        Assert.False(early.TryBuild(ScribeDate.Create(5, 1, 1), shape, out _, out bool before));
        Assert.True(before);
        Assert.True(ScribeRepeat.TryCreate(ScribeRepeatUnit.Month, 1, ScribeRepeatEnd.OnDate, ScribeDate.Create(4, 1, 1), 0, out var endsEarly));
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: endsEarly, useRule: true);
        Assert.Equal(custom, lectern.Document.FindByTaskId(taskId)!.Repeat);

        // An undated task, a checked task and a note refuse a rule.
        Mod.SetTaskDateForPlayer(player.Player, docId, otherId, ScribeDateOperation.SetRepeat, rule: ScribeRepeat.Daily, useRule: true);
        Assert.Null(lectern.Document.FindByTaskId(otherId)!.Repeat);
        Mod.CompleteTaskForPlayer(player.Player, docId, taskId, ScribeCompletionPolicy.Keep);
        Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: ScribeRepeat.Daily, useRule: true);
        Assert.Null(lectern.Document.FindByTaskId(taskId)!.Repeat);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task SetRepeat_ChangesOnlyTheRule_AndNeverInsertsAnInstance_EvenWhenSentTwice()
    {
        var player = await World.JoinPlayer("Repeat8");
        var (lectern, docId, taskId, _) = await Seed(player, World.Spawn.Offset(5, 0, 0));
        int count = lectern.Document.Blocks.Count;

        for (int i = 0; i < 2; i++)
            Mod.SetTaskDateForPlayer(player.Player, docId, taskId, ScribeDateOperation.SetRepeat, rule: ScribeRepeat.Daily, useRule: true);

        Assert.Equal(ScribeRepeat.Daily, lectern.Document.FindByTaskId(taskId)!.Repeat);
        Assert.Equal(count, lectern.Document.Blocks.Count);
        Assert.False(lectern.Document.FindByTaskId(taskId)!.Done);
    }
}

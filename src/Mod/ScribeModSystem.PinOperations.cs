using System;
using System.Collections.Generic;
using System.Linq;
using Gui.Rendering;             // SkiaAssetLoader
using Gui.Rendering.Text;        // FontRegistry, FontWeight
using Gui.Sound;                 // ISoundPlayer, SoundPlayer (UI click sound)
using Scribe.Core;
using SkiaSharp;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace Scribe;

public sealed partial class ScribeModSystem
{
    /// <summary>
    /// Pins/unpins by (DocId, TaskId). Unpin removes from the store without resolving the block, so it works
    /// when the lectern is broken or unloaded. Pin snapshots text/done from the server's own document (never
    /// a client snapshot), recording an empty snapshot if unresolvable. Lock-free; re-pushes the player when
    /// their set changed. Public so the block-entity layer and integration suite use the production path.
    /// </summary>
    public void SetPinForPlayer(IServerPlayer player, Guid docId, Guid taskId, bool pinned,
        string? fallbackText = null, bool fallbackDone = false,
        ScribeBlockKind fallbackKind = ScribeBlockKind.Task, string? fallbackLinkTarget = null,
        string? fallbackTargetItemCode = null, int fallbackTargetQuantity = 1, int fallbackCurrentQuantity = 0,
        string? fallbackLinkLabel = null, int fallbackDepth = 0,
        ScribePinInsert insertEdge = ScribePinInsert.Bottom,
        int fallbackDateYear = 0, int fallbackDateMonth = 0, int fallbackDateDay = 0)
    {
        if (sapi is null || pinStore is null) return;

        bool changed;
        if (pinned)
        {
            string text = fallbackText ?? "";
            bool done = fallbackDone;
            ScribeBlockKind kind = fallbackKind;
            string? linkTarget = fallbackLinkTarget;
            string? targetItemCode = fallbackTargetItemCode;
            int targetQuantity = fallbackTargetQuantity;
            int currentQuantity = fallbackCurrentQuantity;
            string? linkLabel = fallbackLinkLabel;
            int depth = fallbackDepth;
            bool isAcceptedAssignment = false;
            string assignerUid = "";
            string assignedDate = "";
            string? acceptedDate = null;
            double? assignedTimestamp = null;
            double? acceptedTimestamp = null;
            // The client's date is a fallback for an unresolvable document: a Task, Tracker or Link keeps
            // it, and an invalid or partial triple is undated.
            ScribeRepeat? repeat = null;
            ScribeDate? date = ScribeDateRules.CanCarryDate(kind)
                && ScribeDate.TryCreate(fallbackDateYear, fallbackDateMonth, fallbackDateDay, out var fallbackDate)
                    ? fallbackDate
                    : null;
            ScribeDocument? source = null;
            // Prefer the server's document; fall back to the client snapshot for hosts not registered
            // server-side (e.g. Notebooks). The same document drives pin placement.
            if (TryResolveDocHost(docId, out var docHost, player))
            {
                source = docHost!.Document;
                if (source.FindByTaskId(taskId) is { } block)
                {
                    text = block.Text;
                    done = block.Done;
                    kind = block.Kind;
                    linkTarget = block.LinkTarget;
                    targetItemCode = block.TargetItemCode;
                    targetQuantity = block.TargetQuantity;
                    currentQuantity = block.CurrentQuantity;
                    linkLabel = block.LinkLabel;
                    depth = block.Depth;
                    date = ScribePinStore.DatedSnapshot(block);
                    repeat = ScribePinStore.RepeatSnapshot(block);
                    // No client fallback: this field is always resolvable from the document.
                    isAcceptedAssignment = block.Assignment?.State == ScribeAssignmentState.Accepted;
                    if (isAcceptedAssignment)
                    {
                        assignerUid = block.Assignment!.AssignerUid;
                        assignedDate = block.Assignment!.AssignedDate;
                        acceptedDate = block.Assignment!.AcceptedDate;
                        assignedTimestamp = block.Assignment!.AssignedTimestamp;
                        acceptedTimestamp = block.Assignment!.AcceptedTimestamp;
                    }
                }
            }
            changed = pinStore.SetPin(player.PlayerUID, docId, taskId, sapi.World.Calendar.TotalHours, text, done, kind, linkTarget,
                targetItemCode, targetQuantity, currentQuantity, linkLabel, depth, source, insertEdge, isAcceptedAssignment,
                assignerUid, assignedDate, acceptedDate, assignedTimestamp, acceptedTimestamp, date, repeat);
        }
        else
        {
            changed = pinStore.RemovePin(player.PlayerUID, docId, taskId);
        }

        if (changed) PushPinsTo(player);
    }

    /// <summary>
    /// Completes a pinned task by identity. Store-first with write-through: toggles the pin's done-state
    /// in the store (authoritative, so it works with an unresolvable source), writes it through to the source
    /// document when it resolves (acting player only), then applies <paramref name="policy"/>: <c>Sink</c>
    /// keeps the done pin, <c>Unpin</c> removes it, <c>Delete</c> removes the task from the source when it resolves (else only the pin). Removal fires only
    /// on a transition INTO done. The policy is the caller's already-normalized client preference.
    /// Re-pushes once if the set changed. Public so the block-entity layer and integration suite use the production path.
    /// </summary>
    public void CompleteTaskForPlayer(IServerPlayer player, Guid docId, Guid taskId,
        ScribeCompletionPolicy policy = ScribeCompletionPolicy.Sink,
        ScribeSubtaskBehavior behavior = ScribeSubtaskBehavior.Bound)
    {
        if (sapi is null || pinStore is null) return;
        behavior = ScribePlayerSettings.NormalizeSubtaskBehavior(behavior);

        bool? current = pinStore.GetPinDone(player.PlayerUID, docId, taskId);
        if (current is null)
        {
            // Not pinned: toggle the shared document directly; the policy still applies there (Sink→bottom, Delete→remove).
            CompleteUnpinnedTaskAtSource(player, docId, taskId, policy, behavior);
            return;
        }
        bool nowDone = !current.Value;

        // A completion-prompt "accept" is marking the linked quest task done. Read from the pin's own
        // snapshot so it works with an unresolvable source; only a transition INTO done counts.
        if (nowDone && pinStore.GetPin(player.PlayerUID, docId, taskId) is { Kind: ScribeBlockKind.Link } questPin
            && ScribeLinkTarget.IsQuest(questPin.LinkTarget))
        {
            string questSource = ScribeLinkTarget.QuestSource(questPin.LinkTarget) ?? ScribeQuestSource.VsQuest;
            string? questCode = ScribeLinkTarget.QuestCode(questPin.LinkTarget);
            if (questCode is not null)
                RecordQuestDecision(player, questSource, questCode, isCompletion: true, ScribeQuestDecision.Accepted);
        }

        bool changed = pinStore.SetPinDone(player.PlayerUID, docId, taskId, nowDone);
        Trace("  complete: {0}'s pin on task {1} done {2} -> {3}", player.PlayerName, taskId, current.Value, nowDone);

        bool resolved = TryResolveDocHost(docId, out var docHost, player);
        policy = PolicyForSource(policy, resolved ? docHost : null);

        if (resolved)
        {
            // Captured BEFORE the mutation: Delete can remove the block, but the Assignment survives independently.
            var assignmentOnBlock = docHost!.Document.FindByTaskId(taskId)?.Assignment;
            var pinsBefore = pinStore.Get(player.PlayerUID);
            int completedPinIndex = pinsBefore.ToList().FindIndex(p => p.OwnerDocId == docId && p.TaskId == taskId);
            var outcome = ScribeCompletion.ApplyGivenDone(docHost.Document, taskId, nowDone, policy, behavior,
                RepeatContextFor(docHost));
            if (outcome.DocChanged) docHost.PersistFromReader();
            NotifyAssignmentDoneChanged(taskId, nowDone, assignmentOnBlock);
            ReportInstanceSkipped(player, outcome);

            foreach (var id in outcome.DeletedTaskIds)
                changed |= pinStore.RemovePin(player.PlayerUID, docId, id);

            if (outcome.ShouldRemovePin)
            {
                foreach (var id in outcome.AffectedTaskIds)
                    changed |= pinStore.RemovePin(player.PlayerUID, docId, id);
                Trace("  policy {0}: removed {1}'s pins on mutated tasks", policy, player.PlayerName);
            }
            else
            {
                foreach (var id in outcome.AffectedTaskIds)
                    changed |= pinStore.SetPinDone(player.PlayerUID, docId, id, nowDone);
            }

            if (outcome.Inserted is { } instance)
                changed |= PinNextInstance(player, docId, docHost.Document, instance, taskId, completedPinIndex);
        }
        else
        {
            // Unresolvable (e.g. Notebook not in inventory): nothing to mutate, but assignment-completion
            // derivation is addressed by taskId alone and still runs.
            Trace("  complete: doc {0} unresolvable for task {1} — deriving assignment completion from the store only", docId, taskId);
            NotifyAssignmentDoneChanged(taskId, nowDone, null);

            if (ScribeCompletion.Decide(nowDone, policy).ShouldRemovePin)
                changed |= pinStore.RemovePin(player.PlayerUID, docId, taskId);
        }

        if (changed) PushPinsTo(player);
    }

    /// <summary>
    /// Edits a pinned task's text by identity; best-effort write-through like <see cref="CompleteTaskForPlayer"/>.
    /// Sets the source task's text lock-free via <see cref="BlockEntityScribeLectern.SetTaskTextFromReader"/>
    /// when it resolves, and always refreshes the acting player's pin snapshot. Only that player's pin is
    /// touched; a blank edit is rejected end-to-end. Re-pushes when changed. Public for the integration suite.
    /// </summary>
    public void EditPinnedTaskForPlayer(IServerPlayer player, Guid docId, Guid taskId, string text)
    {
        if (sapi is null || pinStore is null) return;
        if (string.IsNullOrWhiteSpace(text)) return; // reject blank/whitespace-only end-to-end

        // Only edit through pins the player actually holds — an edit is a pin action, not a document RPC.
        if (pinStore.GetPinDone(player.PlayerUID, docId, taskId) is null)
        {
            Trace("  edit: {0} has no pin on task {1} — ignored", player.PlayerName, taskId);
            return;
        }

        // Best-effort; a gone source just skips this.
        if (TryResolveDocHost(docId, out var docHost, player)) docHost!.SetTaskTextFromReader(taskId, text);

        bool changed = pinStore.SetPinText(player.PlayerUID, docId, taskId, text);
        if (changed) PushPinsTo(player);
    }

    /// <summary>
    /// Sets the depth of the acting player's own pin by identity, clamped to [0, 1], and re-pushes that player's pins.
    /// Never touches the source document or another player's pins; a no-op when the player holds no such pin.
    /// Public for the integration suite.
    /// </summary>
    public void SetPinDepthForPlayer(IServerPlayer player, Guid docId, Guid taskId, int depth)
    {
        if (sapi is null || pinStore is null) return;
        if (pinStore.SetPinDepth(player.PlayerUID, docId, taskId, depth)) PushPinsTo(player);
    }

    /// <summary>
    /// Deletes a pinned task by identity, independent of completion policy: removes it lock-free from the
    /// source via <see cref="BlockEntityScribeLectern.DeleteTaskFromReader"/> when it resolves, and always
    /// removes the acting player's pin. With <paramref name="respectEditorLock"/> the delete is refused (nothing
    /// removed, the player told the document is being edited) while another player holds the document's editor
    /// lock. Public for the integration suite.
    /// </summary>
    public void DeleteTaskForPlayer(IServerPlayer player, Guid docId, Guid taskId,
        ScribeSubtaskBehavior behavior = ScribeSubtaskBehavior.Bound, bool respectEditorLock = false)
    {
        if (sapi is null || pinStore is null) return;
        behavior = ScribePlayerSettings.NormalizeSubtaskBehavior(behavior);

        IReadOnlyList<Guid> deleted = new[] { taskId };
        if (TryResolveDocHost(docId, out var docHost, player))
        {
            if (respectEditorLock && docHost!.IsEditorLockHeldByOther(player.PlayerUID))
            {
                player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"));
                return;
            }

            // Captured BEFORE the delete — the block is about to be removed from the document.
            var assignmentOnBlock = docHost!.Document.FindByTaskId(taskId)?.Assignment;
            deleted = ScribeCompletion.ApplyDelete(docHost.Document, taskId, behavior);
            if (deleted.Count > 0) docHost.PersistFromReader();
            if (deleted.Contains(taskId)) NotifyAssignmentDiscardOnDelete(taskId, assignmentOnBlock, player.PlayerUID);
            Trace("  delete: removed {0} row(s) from source doc {1}", deleted.Count, docId);
        }
        else
        {
            Trace("  delete: source unresolvable for task {0} — pin removed only", taskId);
        }

        bool changed = false;
        foreach (var id in deleted)
            changed |= pinStore.RemovePin(player.PlayerUID, docId, id);
        if (changed) PushPinsTo(player);
    }

    /// <summary>
    /// Applies one date operation to a task from a read view, by identity. Resolves the document and refuses (the
    /// document unchanged) when another player holds the editor lock (the player is told), the document is
    /// read-only, the task is unknown or not datable, or the date is invalid; a repeat change on an undated task
    /// is ignored. A repeat change is made from <paramref name="rule"/> when <paramref name="useRule"/> is set (an
    /// invalid rule, <paramref name="ruleValid"/> false, is refused), else from the older <paramref name="repeat"/>
    /// flag (true is Yearly). A task that exists but is not datable, or a read-only document, also tells the player. An accepted change persists through the host. Every refusal re-sends the authoritative document
    /// (<see cref="IScribeDocumentHost.PersistFromReader"/>) so the sender's optimistic copy reverts. Public for the
    /// integration suite.
    /// </summary>
    public void SetTaskDateForPlayer(IServerPlayer player, Guid docId, Guid taskId, ScribeDateOperation operation,
        int year = 0, int month = 0, int day = 0, bool repeat = false,
        ScribeRepeat? rule = null, bool useRule = false, bool ruleValid = true)
    {
        if (sapi is null) return;
        if (!TryResolveDocHost(docId, out var docHost, player))
        {
            Trace("  set-date: source unresolvable for task {0} — ignored", taskId);
            return;
        }

        if (docHost!.IsEditorLockHeldByOther(player.PlayerUID))
        {
            player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"));
            docHost.PersistFromReader();
            return;
        }

        // A row that exists but cannot take the operation (an assigned row, a note, a repeat on a Tracker or Link) or sits in a read-only document is
        // reported. Invalid dates, unknown tasks and no-op changes stay silent.
        if (ScribeDateRules.ShouldReportDateRefusal(docHost.Document.FindByTaskId(taskId), docHost.Policy.ReadOnly,
                repeatChange: operation == ScribeDateOperation.SetRepeat))
        {
            player.SendIngameError("scribe-date-refused", Lang.Get("scribe:scribe-gui-date-refused"));
        }

        bool changed = !docHost.Policy.ReadOnly && operation switch
        {
            ScribeDateOperation.SetDate => ScribeDate.TryCreate(year, month, day, out var date)
                && docHost.Document.TrySetTaskDate(taskId, date),
            ScribeDateOperation.ClearDate => docHost.Document.TryClearTaskDate(taskId),
            ScribeDateOperation.SetRepeat => ruleValid
                && TrySetRepeat(docHost.Document, taskId, useRule ? rule : repeat ? ScribeRepeat.Yearly : null),
            _ => false,
        };

        // An unchanged result is also a refusal or a no-op; either way the sender's copy is made authoritative.
        docHost.PersistFromReader();
        if (changed) RefreshPinDates(docId, docHost.Document, Array.Empty<string>());
        Trace("  set-date: {0} on task {1} -> {2}", operation, taskId, changed ? "applied" : "refused");
    }

    /// <summary>
    /// Flips a task row's depth in its document, by identity, from a read view. Refused (the player told, the
    /// document unchanged) while another player holds the editor lock or when the document is read-only; an unknown
    /// task changes nothing. Every outcome re-sends the authoritative document
    /// (<see cref="IScribeDocumentHost.PersistFromReader"/>) so the sender's optimistic copy is replaced. Pins keep
    /// their own depth. Public for the integration suite.
    /// </summary>
    public void ToggleTaskIndentForPlayer(IServerPlayer player, Guid docId, Guid taskId)
    {
        if (sapi is null) return;
        if (!TryResolveDocHost(docId, out var docHost, player))
        {
            Trace("  toggle-indent: source unresolvable for task {0} — ignored", taskId);
            return;
        }

        if (docHost!.IsEditorLockHeldByOther(player.PlayerUID))
        {
            player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"));
            docHost.PersistFromReader();
            return;
        }

        bool changed = !docHost.Policy.ReadOnly && docHost.Document.TryToggleDepth(taskId);
        docHost.PersistFromReader();
        Trace("  toggle-indent: task {0} -> {1}", taskId, changed ? "applied" : "refused");
    }

    /// <summary>Applies a repeat rule (or none) to a task, refusing an On a date end before the task's own date.</summary>
    private bool TrySetRepeat(ScribeDocument document, Guid taskId, ScribeRepeat? rule)
    {
        if (rule is { } r && document.FindByTaskId(taskId)?.Date is { } taskDate
            && ScribeRepeatPresets.EndsBeforeTask(r, taskDate, ScribeWorldCalendar.Shape(sapi!.World)))
            return false;
        return document.TrySetTaskRepeat(taskId, rule);
    }

    /// <summary>
    /// Adds one plain Task dated <paramref name="year"/>/<paramref name="month"/>/<paramref name="day"/> to a
    /// document from a read view. Resolves the document and refuses (the document unchanged) when another player
    /// holds the editor lock (the player is told), the document is read-only, the text is blank or the date is
    /// invalid. The position follows <paramref name="insert"/> against the server's own document. Every outcome
    /// re-sends the authoritative document (<see cref="IScribeDocumentHost.PersistFromReader"/>) so the sender's
    /// optimistic copy is replaced. Public for the integration suite.
    /// </summary>
    public void AddDatedTaskForPlayer(IServerPlayer player, Guid docId, string? text, int year, int month, int day,
        ScribeNewTaskInsert insert)
    {
        if (sapi is null) return;
        if (!TryResolveDocHost(docId, out var docHost, player))
        {
            Trace("  add-dated-task: source unresolvable for doc {0} — ignored", docId);
            return;
        }

        if (docHost!.IsEditorLockHeldByOther(player.PlayerUID))
        {
            player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"));
            docHost.PersistFromReader();
            return;
        }

        bool changed = !docHost.Policy.ReadOnly
            && ScribeDate.TryCreate(year, month, day, out var date)
            && docHost.Policy.CanAdd(docHost.Document.BlockCount)
            && docHost.Document.TryAddDatedTask(text, date, docHost.Document.InsertIndex(insert));

        docHost.PersistFromReader();
        Trace("  add-dated-task: {0}", changed ? "applied" : "refused");
    }

    /// <summary>
    /// Adds Handbook-built Tracker, Link or Craft blocks dated <paramref name="year"/>/<paramref name="month"/>/
    /// <paramref name="day"/> to a document from a read view. Resolves the document and refuses (the document
    /// unchanged) when another player holds the editor lock (the player is told), the document is read-only, the
    /// date is invalid or <see cref="ScribeDocument.TryAddDatedBlocks"/> rejects the blocks. The position follows
    /// <paramref name="insert"/> against the server's own document. Every outcome re-sends the authoritative
    /// document so the sender's optimistic copy is replaced. Public for the integration suite.
    /// </summary>
    public void AddDatedBlocksForPlayer(IServerPlayer player, Guid docId, byte[]? blocks, int year, int month, int day,
        ScribeNewTaskInsert insert)
    {
        if (sapi is null) return;
        if (!TryResolveDocHost(docId, out var docHost, player))
        {
            Trace("  add-dated-blocks: source unresolvable for doc {0} — ignored", docId);
            return;
        }

        if (docHost!.IsEditorLockHeldByOther(player.PlayerUID))
        {
            player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"));
            docHost.PersistFromReader();
            return;
        }

        bool changed = !docHost.Policy.ReadOnly
            && ScribeDate.TryCreate(year, month, day, out var date)
            && ScribeDocumentCodec.TryDeserialize(blocks, out var parsed) && parsed is not null
            && docHost.Document.TryAddDatedBlocks(parsed.Blocks, date, docHost.Document.InsertIndex(insert));

        docHost.PersistFromReader();
        Trace("  add-dated-blocks: {0}", changed ? "applied" : "refused");
    }

    /// <summary>
    /// Reorders the acting player's own pin list into a client-supplied order (unknown/duplicate ids
    /// ignored, omitted pins preserved). Never touches document block order or another player's list.
    /// Re-pushes when the order changed. Public for the integration suite.
    /// </summary>
    public void ReorderPinsForPlayer(IServerPlayer player, IReadOnlyList<(Guid DocId, Guid TaskId)> order)
    {
        if (sapi is null || pinStore is null) return;
        if (pinStore.ReorderPins(player.PlayerUID, order)) PushPinsTo(player);
    }

    /// <summary>
    /// Writes a Tracker's live <c>CurrentQuantity</c> by identity from a client count engine's
    /// <see cref="ScribeSetTrackerQuantityMessage"/>. Resolves the document (registry, or scanning the player's
    /// inventory) and writes the clamped count lock-free via
    /// <see cref="IScribeDocumentHost.SetTrackerCurrentQuantityFromReader"/>. Best-effort no-op when unresolvable,
    /// gone, or not a Tracker. Not a pin action. Public for the integration suite.
    /// </summary>
    public void SetTrackerQuantityForPlayer(IServerPlayer player, Guid docId, Guid taskId, int quantity)
    {
        if (sapi is null) return;
        if (TryResolveDocHost(docId, out var docHost, player))
            docHost!.SetTrackerCurrentQuantityFromReader(taskId, quantity);
    }

    /// <summary>
    /// Writes a QuestObjective's live <c>CurrentQuantity</c> by identity from the quest watcher's
    /// <see cref="ScribeSetQuestObjectiveProgressMessage"/>. Like <see cref="SetTrackerQuantityForPlayer"/> but
    /// through <see cref="IScribeDocumentHost.SetQuestObjectiveProgressFromReader"/> so it never shares a gate
    /// with the Tracker/Craft engine. Best-effort no-op; no pin involvement. Public for the integration suite.
    /// </summary>
    public void SetQuestObjectiveProgressForPlayer(IServerPlayer player, Guid docId, Guid taskId, int quantity)
    {
        if (sapi is null) return;
        if (TryResolveDocHost(docId, out var docHost, player))
            docHost!.SetQuestObjectiveProgressFromReader(taskId, quantity);
    }

    /// <summary>
    /// Writes a Read View filter pill + collapsed-group set from <see cref="ScribeSetReadViewStateMessage"/>,
    /// resolving the document like <see cref="SetTrackerQuantityForPlayer"/> and writing via
    /// <see cref="IScribeDocumentHost.SetReadViewStateFromReader"/>. Best-effort no-op when unresolvable.
    /// Public for the integration suite.
    /// </summary>
    public void SetReadViewStateForPlayer(IServerPlayer player, Guid docId, byte filterCategory, IReadOnlyCollection<Guid> collapsedGroupIds)
    {
        if (sapi is null) return;
        if (TryResolveDocHost(docId, out var docHost, player))
            docHost!.SetReadViewStateFromReader(filterCategory, collapsedGroupIds);
    }

    /// <summary>The completion policy to apply to a task of <paramref name="host"/>'s document. A read-only
    /// (hard/fired) tablet collapses every policy but <c>Keep</c> to <see cref="ScribeCompletionPolicy.Unpin"/>: it can
    /// neither be reordered nor lose tasks and must not strand a pin on the HUD. Otherwise the player's choice
    /// applies. An unresolvable (null) source keeps the policy.</summary>
    private static ScribeCompletionPolicy PolicyForSource(
        ScribeCompletionPolicy policy, IScribeDocumentHost? host)
    {
        if (host is null) return policy;
        if (host.Policy.ReadOnly) return policy == ScribeCompletionPolicy.Keep ? policy : ScribeCompletionPolicy.Unpin;
        return policy;
    }

    /// <summary>Resolves a docId to a host: registry first (Lecterns), else a transient host from a matching
    /// Notebook/Tablet in the acting player's inventory (those register only client-side).</summary>
    private bool TryResolveDocHost(Guid docId, out IScribeDocumentHost? host,
        IServerPlayer? player = null)
    {
        if (_hostRegistry.TryGetValue(docId, out host)) return true;

        if (player is null || sapi is null) return false;

        foreach (var inv in player.InventoryManager.InventoriesOrdered)
        {
            IEnumerable<ItemSlot>? slots;
            try { slots = new List<ItemSlot>(inv); }
            catch { continue; }

            foreach (var slot in slots)
            {
                if (slot is null) continue;
                if (slot.Itemstack?.Collectible is not IScribeDocumentItem) continue;
                if (!ScribeDocumentAttributes.TryReadFrom(slot.Itemstack, out var doc) || doc is null) continue;
                if (doc.DocId != docId) continue;
                // Tier-correct host so the policy/title apply server-side; both derive from NotebookHost.
                var nbHost = slot.Itemstack.Collectible is ItemScribeTablet
                    ? new TabletHost(slot)
                    : new NotebookHost(slot);
                nbHost.AttachServerContext(sapi, player);
                host = nbHost;
                return true;
            }
        }
        return false;
    }

    /// <summary>What a completion on <paramref name="host"/> needs to make the next instance of a repeating task:
    /// today's date and calendar from the world, a fresh id source and the host's capacity. Null for a read-only
    /// host, which never repeats.</summary>
    private ScribeRepeatContext? RepeatContextFor(IScribeDocumentHost host) =>
        sapi is null || host.Policy.ReadOnly
            ? null
            : new ScribeRepeatContext(ScribeWorldCalendar.Today(sapi.World), ScribeWorldCalendar.Shape(sapi.World),
                Guid.NewGuid, host.Policy);

    /// <summary>Tells the completing player when a repeating task's next instance could not be made because the
    /// document is full. The completion itself went ahead.</summary>
    private static void ReportInstanceSkipped(IServerPlayer player, ScribeCompletion.LocalOutcome outcome)
    {
        if (!outcome.InsertSkippedFull) return;
        player.SendMessage(GlobalConstants.GeneralChatGroup, Lang.Get("scribe:scribe-repeat-full"), EnumChatType.Notification);
    }

    /// <summary>Pins the next instance of a repeating task for the player who completed it, when they had the
    /// task pinned and are below the pin limit. The new pin sits directly after the completed task's pin when
    /// that pin remains (Keep, Sink) and in its place when the policy removed it. Other players' pins are not
    /// touched. Returns true when the player's pins changed.</summary>
    private bool PinNextInstance(IServerPlayer player, Guid docId, ScribeDocument source, ScribeBlock instance,
        Guid completedTaskId, int completedPinIndex)
    {
        if (sapi is null || pinStore is null || completedPinIndex < 0) return false;
        string uid = player.PlayerUID;
        if (!pinStore.SetPin(uid, docId, instance.TaskId, sapi.World.Calendar.TotalHours, instance.Text, lastKnownDone: false,
                depth: 0, source: source, date: ScribePinStore.DatedSnapshot(instance), repeat: ScribePinStore.RepeatSnapshot(instance)))
            return false;

        var order = pinStore.Get(uid).Select(p => (p.OwnerDocId, p.TaskId)).ToList();
        order.Remove((docId, instance.TaskId));
        int completedAt = order.IndexOf((docId, completedTaskId));
        order.Insert(completedAt >= 0 ? completedAt + 1 : Math.Min(completedPinIndex, order.Count), (docId, instance.TaskId));
        pinStore.ReorderPins(uid, order);
        return true;
    }

    /// <summary>Toggles an UNPINNED document task directly on the shared source. No store involvement, but the
    /// policy still applies on a transition INTO done: <c>Sink</c> moves it to the bottom, <c>Delete</c> removes it,
    /// <c>Keep</c>/<c>Unpin</c> just toggle. No-op when unresolvable.</summary>
    private void CompleteUnpinnedTaskAtSource(IServerPlayer player, Guid docId, Guid taskId,
        ScribeCompletionPolicy policy, ScribeSubtaskBehavior behavior)
    {
        if (!TryResolveDocHost(docId, out var docHost, player))
        {
            Trace("  complete(unpinned): doc {0} unresolvable — nothing to toggle", docId);
            return;
        }
        var block = docHost!.Document.FindByTaskId(taskId);
        if (block is null || !block.IsCompletable)
        {
            Trace("  complete(unpinned): task {0} not found in doc {1}", taskId, docId);
            return;
        }
        bool nowDone = !block.Done;

        // A read-only tablet collapses every mutating policy to Unpin, leaving a plain toggle.
        policy = PolicyForSource(policy, docHost);

        var outcome = ScribeCompletion.ApplyGivenDone(docHost.Document, taskId, nowDone, policy, behavior,
            RepeatContextFor(docHost));
        if (outcome.DocChanged) docHost.PersistFromReader();
        NotifyAssignmentDoneChanged(taskId, nowDone, block.Assignment);
        ReportInstanceSkipped(player, outcome);
        Trace("  complete(unpinned): task {0} toggled to done={1} (affected {2})", taskId, nowDone, outcome.AffectedTaskIds.Count);
    }

    /// <summary>
    /// Records, on the player's own pins, the dates they reminded for. Entries the store refuses (unknown or
    /// orphaned pin, stale date, already recorded) are skipped; when at least one was stored the player's pins are
    /// pushed once. Public for the integration suite.
    /// </summary>
    public void MarkRemindedForPlayer(IServerPlayer player, IReadOnlyList<(Guid DocId, Guid TaskId, ScribeDate Date)> entries)
    {
        if (sapi is null || pinStore is null) return;
        bool changed = false;
        foreach (var (docId, taskId, date) in entries)
        {
            changed |= pinStore.MarkReminded(player.PlayerUID, docId, taskId, date);
        }
        Trace("mark-reminded from {0}: {1} entries, {2}", player.PlayerName, entries.Count, changed ? "stored" : "no change");
        if (changed) PushPinsTo(player);
    }

    /// <summary>
    /// Runs the pin store's one-time upgrade pass (<see cref="ScribePinStore.RecordPassedReminders"/>) when it was
    /// loaded from an older version, then pushes each online holder whose pins changed. Public for the
    /// integration suite.
    /// </summary>
    public void RunReminderUpgradePass()
    {
        if (sapi is null || pinStore is null || !pinStore.NeedsReminderUpgrade) return;
        var changed = pinStore.RecordPassedReminders(ScribeWorldCalendar.Today(sapi.World), ScribeWorldCalendar.Shape(sapi.World));
        foreach (var uid in changed)
        {
            if (sapi.World.PlayerByUid(uid) is IServerPlayer player) PushPinsTo(player);
        }
    }

    /// <summary>Re-pushes a player their own full pin set (server → client); never anyone else's.</summary>
    public void PushPinsTo(IServerPlayer player)
    {
        if (sapi is null || pinStore is null) return;
        var bytes = ScribePinCodec.SerializeList(pinStore.Get(player.PlayerUID));
        sapi.Network.GetChannel(NetworkChannelName).SendPacket(new ScribePinnedSetMessage { PinnedRefBytes = bytes }, player);
    }

    /// <summary>Copies the document's dates onto every holder's pins of it
    /// (<see cref="ScribePinStore.RefreshDatesForDocument"/>) and pushes each online holder whose pins changed and
    /// who is not in <paramref name="alreadyPushed"/>.</summary>
    public void RefreshPinDates(Guid docId, ScribeDocument document, IReadOnlyList<string> alreadyPushed)
    {
        if (pinStore is null) return;
        var changed = pinStore.RefreshDatesForDocument(docId, document);
        PushPinsTo(changed.Where(uid => !alreadyPushed.Contains(uid)).ToList());
    }

    /// <summary>Reconciles the acting player's pins into an edited document and refreshes every holder's pin
    /// dates, pushing each affected online player once.</summary>
    public void ReconcilePinsAfterEdit(string actingPlayerUid, Guid docId, ScribeDocument document)
    {
        if (pinStore is null) return;
        var reconciled = pinStore.ReconcileSnapshotsForActor(actingPlayerUid, docId, document);
        PushPinsTo(reconciled);
        RefreshPinDates(docId, document, reconciled);
    }

    /// <summary>Re-pushes each listed online player their own pin set; offline uids are skipped (synced on next join).</summary>
    public void PushPinsTo(IReadOnlyList<string> playerUids)
    {
        if (sapi is null) return;
        foreach (var uid in playerUids)
        {
            if (sapi.World.PlayerByUid(uid) is IServerPlayer player) PushPinsTo(player);
        }
    }

}

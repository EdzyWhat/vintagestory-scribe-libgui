using System;
using System.Collections.Generic;
using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Config;

namespace Scribe;

/// <summary>
/// Client-side date reminders: a 1 Hz ticker over the player's pins (independent of the HUD) that decides which
/// pins are reminding, records the date each reminded for on the server in one batched message, writes the
/// optional chat line and publishes the reminding set for the HUD and Pin Tab chips. The decisions live in
/// <see cref="ScribeReminderPlanner"/>; this file only samples the game and applies the plan.
/// </summary>
public sealed partial class ScribeModSystem
{
    private const int ReminderTaskTextMax = 60;

    private readonly ScribeReminderState reminderState = new();
    private readonly HashSet<ScribeReminderKey> reminderSent = new();
    private IReadOnlyDictionary<ScribeReminderKey, ScribeReminderPrevious> reminderPrevious =
        new Dictionary<ScribeReminderKey, ScribeReminderPrevious>();
    private bool pinListReceived;
    private bool reminderFirstEvaluationDone;
    private long reminderTickId;

    /// <summary>The pins reminding right now (client only).</summary>
    internal ScribeReminderState ReminderState => reminderState;

    private void StartReminderTicker(ICoreClientAPI api)
    {
        reminderTickId = api.World.RegisterGameTickListener(_ => ReminderTick(), 1000);
    }

    private void StopReminderTicker()
    {
        if (reminderTickId == 0 || capi is null) return;
        capi.World.UnregisterGameTickListener(reminderTickId);
        reminderTickId = 0;
    }

    private void ReminderTick()
    {
        // The first evaluation waits for the server's first pin list, so the join report never sees an empty set.
        if (capi is null || !pinListReceived) return;

        var settings = MySettings;
        var (today, hour, hoursPerDay) = ScribeWorldCalendar.SampleNow(capi.World);
        var shape = ScribeWorldCalendar.Shape(capi.World);
        var pins = myPinList;

        var current = new List<ScribeReminderPin>(pins.Count);
        var remindingNow = new HashSet<(Guid, Guid)>();
        foreach (var pin in pins)
        {
            bool reminding = ScribeDateRules.IsReminding(ScribeReminderInput.For(pin), today, hour, hoursPerDay, settings, shape);
            if (reminding) remindingNow.Add((pin.OwnerDocId, pin.TaskId));
            current.Add(new ScribeReminderPin(pin.OwnerDocId, pin.TaskId, pin.Date, pin.LastKnownDone, reminding, pin.RemindedDate));
        }

        int settingsStamp = (int)settings.ReminderTime * 16 + settings.RemindDaysAhead;
        bool first = !reminderFirstEvaluationDone;
        reminderFirstEvaluationDone = true;

        var plan = ScribeReminderPlanner.Plan(current, reminderPrevious, reminderSent, first, settingsStamp, settings.ChatReminders);
        reminderPrevious = plan.Next;

        if (plan.Record.Count > 0) SendMarkReminded(plan.Record);
        WriteReminderLine(plan, pins, settings);

        if (reminderState.Replace(remindingNow)) MyPinsChanged?.Invoke();
    }

    private void SendMarkReminded(IReadOnlyList<ScribeReminderKey> keys)
    {
        var message = new ScribeMarkRemindedMessage
        {
            DocIds = new List<byte[]>(keys.Count),
            TaskIds = new List<byte[]>(keys.Count),
            Years = new List<int>(keys.Count),
            Months = new List<int>(keys.Count),
            Days = new List<int>(keys.Count),
        };
        foreach (var key in keys)
        {
            message.DocIds.Add(key.DocId.ToByteArray());
            message.TaskIds.Add(key.TaskId.ToByteArray());
            message.Years.Add(key.Date.Year);
            message.Months.Add(key.Date.Month);
            message.Days.Add(key.Date.Day);
        }
        capi!.Network.GetChannel(NetworkChannelName).SendPacket(message);
    }

    private void WriteReminderLine(ScribeReminderPlan plan, IReadOnlyList<ScribePinnedRef> pins, ScribePlayerSettings settings)
    {
        switch (plan.Line)
        {
            case ScribeReminderLine.Single:
            {
                var key = plan.Announce[0];
                ScribePinnedRef? pin = null;
                foreach (var candidate in pins)
                {
                    if (candidate.OwnerDocId == key.DocId && candidate.TaskId == key.TaskId) { pin = candidate; break; }
                }
                if (pin is null) return;
                string status = ScribeRowChips.For(capi!.World, pin.Date, done: false, completable: true, settings.DateOrder)?.Text ?? "";
                capi.ShowChatMessage(Lang.Get("scribe:reminder-line", ReminderDisplayText(pin), status));
                break;
            }
            case ScribeReminderLine.Count:
                capi!.ShowChatMessage(Lang.Get("scribe:reminder-count-line", plan.Count));
                break;
            case ScribeReminderLine.Away:
                capi!.ShowChatMessage(Lang.Get("scribe:reminder-away-line", plan.Count));
                break;
        }
    }

    /// <summary>The text a pin's row shows, for the chat line: a Task's text, a Tracker's have / need counter and item,
    /// a Link's label or item. The count is the carried count when it can be taken (reminders run with the HUD
    /// hidden), else the pin's last-known count. The name part is shortened and escaped; the counter is not
    /// counted toward the limit.</summary>
    private string ReminderDisplayText(ScribePinnedRef pin)
    {
        string? name = null;
        int have = pin.CurrentQuantity;
        if (pin.Kind is ScribeBlockKind.Tracker or ScribeBlockKind.Link)
        {
            string? code = pin.Kind == ScribeBlockKind.Tracker ? pin.TargetItemCode : pin.LinkTarget;
            name = ScribeItemRef.ResolveDisplay(capi!.World, code, pin.LinkLabel).Name;
            if (pin.Kind == ScribeBlockKind.Tracker && capi.World.Player is { } player
                && ScribeTrackerCounter.TryResolveIngredient(capi.World, pin.TargetItemCode, out var ingredient)
                && ingredient is not null)
                have = ScribeTrackerCounter.CountCarried(player, ingredient);
        }
        return ScribeDisplayText.Compose(pin.Kind, ShortenForChat(pin.LastKnownText),
            name is null ? null : ShortenForChat(name), have, pin.TargetQuantity);
    }

    /// <summary>Task text for a chat line: cut to <see cref="ReminderTaskTextMax"/> characters with an ellipsis and
    /// with the characters chat markup treats specially escaped.</summary>
    internal static string ShortenForChat(string text)
    {
        string flat = text.Replace('\n', ' ').Trim();
        if (flat.Length > ReminderTaskTextMax) flat = flat[..(ReminderTaskTextMax - 1)] + "…";
        return flat.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}

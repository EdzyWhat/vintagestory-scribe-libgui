using Atlas.Api;
using Atlas.XUnit;
using Scribe;
using Scribe.Core;

namespace Integration.Tests;

/// <summary>The server half of date reminders: recording the date a pin reminded for, per player, validated
/// against the pin's current date, kept across snapshot refreshes and saves, and the one-time upgrade pass.</summary>
public class ReminderScenarios : AtlasScenarioBase
{
    private ScribeModSystem Mod => World.Api.ModLoader.GetModSystem<ScribeModSystem>();

    private static readonly ScribeDate DueDate = ScribeDate.Create(3, 5, 25);

    private ScribePinnedRef PinOf(ITestPlayer player, Guid docId, Guid taskId) =>
        Mod.PinStore!.GetPin(player.Player.PlayerUID, docId, taskId)!;

    private void Pin(ITestPlayer player, Guid docId, Guid taskId, ScribeDate? date = null) =>
        Mod.SetPinForPlayer(player.Player, docId, taskId, pinned: true, fallbackText: "Pay the toll",
            fallbackDateYear: date?.Year ?? 0, fallbackDateMonth: date?.Month ?? 0, fallbackDateDay: date?.Day ?? 0);

    [AtlasScenario(RollbackWorld = true)]
    public async Task MarkReminded_StoresTheDate_OnTheSendersPinOnly()
    {
        var a = await World.JoinPlayer("RemindA");
        var b = await World.JoinPlayer("RemindB");
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        Pin(a, docId, taskId, DueDate);
        Pin(b, docId, taskId, DueDate);

        Mod.MarkRemindedForPlayer(a.Player, new[] { (docId, taskId, DueDate) });

        Assert.Equal(DueDate, PinOf(a, docId, taskId).RemindedDate);
        Assert.Null(PinOf(b, docId, taskId).RemindedDate);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task MarkReminded_IgnoresAStaleDate_AnUnknownPin_AndStillProcessesTheOthers()
    {
        var player = await World.JoinPlayer("RemindStale");
        var docId = Guid.NewGuid();
        var good = Guid.NewGuid();
        var stale = Guid.NewGuid();
        Pin(player, docId, good, DueDate);
        Pin(player, docId, stale, DueDate);

        Mod.MarkRemindedForPlayer(player.Player, new[]
        {
            (docId, stale, ScribeDate.Create(3, 5, 26)),
            (docId, Guid.NewGuid(), DueDate),
            (docId, good, DueDate),
        });

        Assert.Null(PinOf(player, docId, stale).RemindedDate);
        Assert.Equal(DueDate, PinOf(player, docId, good).RemindedDate);
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task MarkReminded_SurvivesASaveAndReload_AndADateChangeKeepsIt()
    {
        var player = await World.JoinPlayer("RemindSave");
        var docId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        Pin(player, docId, taskId, DueDate);
        Mod.MarkRemindedForPlayer(player.Player, new[] { (docId, taskId, DueDate) });

        var bytes = Mod.PinStore!.SerializePins();
        Mod.PinStore.LoadFrom(bytes);

        var pin = PinOf(player, docId, taskId);
        Assert.Equal(DueDate, pin.RemindedDate);
        Assert.False(Mod.PinStore.NeedsReminderUpgrade);

        // A later date does not erase the recorded one, and the new date is not yet reminded for.
        pin.Date = ScribeDate.Create(3, 5, 26);
        Assert.Equal(DueDate, PinOf(player, docId, taskId).RemindedDate);
        Assert.False(Mod.PinStore.MarkReminded(player.Player.PlayerUID, docId, taskId, DueDate));
    }

    [AtlasScenario(RollbackWorld = true)]
    public async Task Upgrade_RecordsPassedDates_Once()
    {
        var player = await World.JoinPlayer("RemindUp");
        var docId = Guid.NewGuid();
        var yesterday = Guid.NewGuid();
        var today = Guid.NewGuid();
        var tomorrow = Guid.NewGuid();
        var now = ScribeWorldCalendar.Today(World.Api.World);
        var todayDate = now;
        var shape = ScribeWorldCalendar.Shape(World.Api.World);
        int todayOrdinal = ((IScribeCalendarShape)shape).ToOrdinal(now);
        Assert.True(todayOrdinal > 0, "the test world must not be on its very first day");
        var yesterdayDate = shape.FromOrdinal(todayOrdinal - 1);
        var tomorrowDate = shape.FromOrdinal(todayOrdinal + 1);
        Pin(player, docId, yesterday, yesterdayDate);
        Pin(player, docId, today, todayDate);
        Pin(player, docId, tomorrow, tomorrowDate);

        // Rebuild the blob as a v10 store: one player, so the v11 reminded flags are the last bytes per pin.
        var v10 = BuildV10Blob(player.Player.PlayerUID, Mod.PinStore!.Get(player.Player.PlayerUID));
        Mod.PinStore.LoadFrom(v10);
        Assert.True(Mod.PinStore.NeedsReminderUpgrade);

        Mod.RunReminderUpgradePass();

        Assert.Equal(yesterdayDate, PinOf(player, docId, yesterday).RemindedDate);
        Assert.Null(PinOf(player, docId, today).RemindedDate);
        Assert.Null(PinOf(player, docId, tomorrow).RemindedDate);
        Assert.False(Mod.PinStore.NeedsReminderUpgrade);

        // Loading the (now v11) save again does not run it a second time.
        Mod.PinStore.LoadFrom(Mod.PinStore.SerializePins());
        Assert.False(Mod.PinStore.NeedsReminderUpgrade);
    }

    /// <summary>A store blob in the v10 layout: each pin without its trailing hasRemindedDate byte.</summary>
    private static byte[] BuildV10Blob(string uid, IReadOnlyList<ScribePinnedRef> pins)
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write("SPST"u8.ToArray());
            w.Write((byte)10);
            w.Write(1);
            w.Write(uid);
            // A v11 list blob is magic(4) + version(1) + the pin list; drop the header and each pin's last byte
            // by re-serializing one pin at a time with a count of one.
            var list = ScribePinCodec.SerializeList(pins.Select(p => new ScribePinnedRef
            {
                OwnerDocId = p.OwnerDocId, TaskId = p.TaskId, LastKnownText = p.LastKnownText, Date = p.Date,
            }).ToList());
            var body = list.Skip(5).ToArray();
            using var bodyStream = new MemoryStream(body);
            using var r = new BinaryReader(bodyStream);
            int count = r.ReadInt32();
            w.Write(count);
            int perPin = (body.Length - 4) / count;
            for (int i = 0; i < count; i++)
                w.Write(r.ReadBytes(perPin)[..^1]);
        }
        return ms.ToArray();
    }
}

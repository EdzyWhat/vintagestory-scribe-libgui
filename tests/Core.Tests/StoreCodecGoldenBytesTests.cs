using Scribe.Core;
using Xunit;

namespace Scribe.Core.Tests;

/// <summary>
/// Pins the exact serialized bytes of the per-player pin and quest-decision blobs. Round-trip tests alone pass
/// even if the wire format drifts, and these blobs are written into save games, so a drift would orphan every
/// existing save.
/// </summary>
public class StoreCodecGoldenBytesTests
{
    private static readonly Guid DocId = new("00112233-4455-6677-8899-aabbccddeeff");
    private static readonly Guid TaskId = new("ffeeddcc-bbaa-9988-7766-554433221100");

    private static ScribePinnedRef SamplePin() => new()
    {
        OwnerDocId = DocId,
        TaskId = TaskId,
        PinnedAtTotalHours = 12.5,
        LastKnownText = "Find copper",
        LastKnownDone = true,
        TargetQuantity = 3,
        AssignedTimestamp = 2.25,
    };

    private static ScribeQuestDecisionEntry SampleDecision() => new()
    {
        Source = "pf",
        QuestCode = "seafarer-1",
        IsCompletion = true,
        Decision = ScribeQuestDecision.Dismissed,
    };

    [Fact]
    public void PinList_bytes_are_stable()
        => Assert.Equal(PinListHex, Convert.ToHexString(ScribePinCodec.SerializeList(new[] { SamplePin() })));

    [Fact]
    public void PinStore_bytes_are_stable()
        => Assert.Equal(PinStoreHex, Convert.ToHexString(ScribePinCodec.SerializeStore(
            new Dictionary<string, List<ScribePinnedRef>> { ["player-1"] = new() { SamplePin() } })));

    [Fact]
    public void PinList_dated_bytes_are_stable()
    {
        var pin = SamplePin();
        pin.Date = ScribeDate.Create(3, 5, 25);
        Assert.Equal(DatedPinListHex, Convert.ToHexString(ScribePinCodec.SerializeList(new[] { pin })));
    }

    [Fact]
    public void PinList_reminded_bytes_are_stable()
    {
        var pin = SamplePin();
        pin.Date = ScribeDate.Create(3, 5, 25);
        pin.RemindedDate = ScribeDate.Create(4, 6, 15);
        Assert.Equal(RemindedPinListHex, Convert.ToHexString(ScribePinCodec.SerializeList(new[] { pin })));
    }

    [Fact]
    public void QuestDecisionList_bytes_are_stable()
        => Assert.Equal(DecisionListHex, Convert.ToHexString(
            ScribeQuestDecisionCodec.SerializeList(new[] { SampleDecision() })));

    [Fact]
    public void QuestDecisionStore_bytes_are_stable()
        => Assert.Equal(DecisionStoreHex, Convert.ToHexString(ScribeQuestDecisionCodec.SerializeStore(
            new Dictionary<string, List<ScribeQuestDecisionEntry>> { ["player-1"] = new() { SampleDecision() } })));

    private const string PinListHex =
        "5350494E0C0100000033221100554477668899AABBCCDDEEFFCCDDEEFFAABB88997766554433221100000000000000294000010B46696E6420636F707065720000000300000000000000000000000000000000000100000000000002400000" + "00" + "00";
    // The undated list with its hasDate byte (00) replaced by hasDate, year 3, month 5, day 25; the trailing
    // hasRemindedDate and hasRepeat bytes (00) stay.
    private static readonly string DatedPinListHex = PinListHex[..^6] + "01030000000519" + "00" + "00";
    // The dated list with hasRemindedDate, year 4, month 6, day 15.
    private static readonly string RemindedPinListHex = PinListHex[..^6] + "01030000000519" + "0104000000060F" + "00";
    private const string PinStoreHex =
        "535053540C0100000008706C617965722D310100000033221100554477668899AABBCCDDEEFFCCDDEEFFAABB88997766554433221100000000000000294000010B46696E6420636F707065720000000300000000000000000000000000000000000100000000000002400000" + "00" + "00";
    private const string DecisionListHex =
        "5351444C01010000000270660A73656166617265722D310101";
    private const string DecisionStoreHex =
        "53514453010100000008706C617965722D31010000000270660A73656166617265722D310101";
}

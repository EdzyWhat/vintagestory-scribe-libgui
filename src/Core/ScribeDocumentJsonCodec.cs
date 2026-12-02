using System.Text.Json;
using System.Text.Json.Serialization;

namespace Scribe.Core;

/// <summary>
/// A human-readable, versioned <c>ScribeDocument ⇄ JSON</c> codec — the LOSSLESS clipboard export/import
/// lane for the Scriptorium. Parallel to the binary <see cref="ScribeDocumentCodec"/> (persistence/sync).
/// Uses <c>System.Text.Json</c> (BCL, no new dependency).
///
/// Shape (indented, camelCase keys):
/// <code>
/// { "v": 3, "title": "My List",
///   "blocks": [
///     { "kind": "task", "text": "Chop wood", "done": false, "depth": 0 },
///     { "kind": "task", "text": "Harvest festival", "date": "3-5-25", "repeatYearly": true },
///     { "kind": "tracker", "done": false, "depth": 0, "targetItemCode": "game:ingot-copper", "targetQuantity": 8 },
///     { "kind": "link", "linkTarget": "page:craftinginfo-knapping", "linkLabel": "Knapping" },
///     { "kind": "link", "linkTarget": "quest:vsquest:quest-freeghost", "linkLabel": "Free the Ghost",
///       "linkDescription": "..." }
///   ] }
/// </code>
///
/// <para>OMITTED: <c>TaskId</c>/<c>DocId</c> (import mints fresh identity), <c>assignment</c> (place-bound,
/// not shareable), and <c>currentQuantity</c> (derived from carried inventory). Null references are omitted.</para>
///
/// <para>Versioning: <c>"v"</c> is a single counter and a new field is a version bump. Any document with
/// <c>v &gt;= <see cref="MinVersion"/></c> is accepted (a newer producer's extra fields are ignored). A
/// payload lacking <c>v</c> is rejected, so a foreign JSON object can't import as an empty document.
/// v2 added the optional <c>extraInfo</c> key; v3 added the optional <c>date</c> (<c>"Y-M-D"</c>, see
/// <see cref="ScribeDate.TryParse"/>) and <c>repeatYearly</c> keys, on any kind. A malformed or out-of-range
/// <c>date</c> imports undated, and <c>repeatYearly</c> without a valid <c>date</c> reads as not repeating.
/// See docs/CODEC-MIGRATION.md.</para>
/// </summary>
public static class ScribeDocumentJsonCodec
{
    /// <summary>Current JSON format version; bump when adding a field.</summary>
    public const int Version = 3;

    /// <summary>Oldest JSON version still accepted; a lower or missing <c>v</c> is rejected.</summary>
    public const int MinVersion = 1;

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static string Serialize(ScribeDocument doc)
    {
        var dto = new DocDto
        {
            V = Version,
            Title = doc.Title,
            Blocks = new List<BlockDto>(doc.Blocks.Count),
        };
        foreach (var block in doc.Blocks)
        {
            dto.Blocks.Add(new BlockDto
            {
                Kind = ScribeBlockKindToken.ToToken(block.Kind),
                Text = string.IsNullOrEmpty(block.Text) ? null : block.Text,
                Done = block.Done,
                Depth = block.Depth,
                TargetItemCode = block.TargetItemCode,
                TargetQuantity = block.Kind is ScribeBlockKind.Tracker or ScribeBlockKind.Craft or ScribeBlockKind.QuestObjective
                    ? block.TargetQuantity : null,
                LinkTarget = block.LinkTarget,
                LinkLabel = block.LinkLabel,
                LinkDescription = block.LinkDescription,
                RecipeSignature = string.IsNullOrEmpty(block.RecipeSignature) ? null : block.RecipeSignature,
                ExtraInfo = block.ExtraInfo,
                Date = block.Date is { } date ? JsonSerializer.SerializeToElement(date.ToString()) : null,
                Repeat = block.Repeat is { } rule ? SerializeRepeat(rule) : null,
            });
        }
        return JsonSerializer.Serialize(dto, WriteOptions);
    }

    /// <summary>
    /// Deserializes a Scribe JSON export. Returns false (document null) on blank or malformed input or a
    /// payload that is not a Scribe export. Unknown kind tokens degrade to <see cref="ScribeBlockKind.Task"/>,
    /// over-long text is CLIPPED to the shared caps, the block cap is enforced, and every block gets a FRESH
    /// <see cref="ScribeBlock.TaskId"/> so an import never carries a pin. Never throws.
    /// </summary>
    public static bool TryDeserialize(string? json, out ScribeDocument? document)
    {
        document = null;
        if (string.IsNullOrWhiteSpace(json)) return false;

        DocDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<DocDto>(json, ReadOptions);
        }
        catch (JsonException)
        {
            return false;
        }

        if (dto is null) return false;
        // A foreign JSON object lacks "v" (parses to 0); reject it so it can't import as an empty document an Overwrite would use to wipe the target.
        if (dto.V < MinVersion) return false;

        var blocks = new List<ScribeBlock>(dto.Blocks?.Count ?? 0);
        if (dto.Blocks is not null)
        {
            foreach (var b in dto.Blocks)
            {
                if (blocks.Count >= ScribeDocumentCodec.MaxBlocks) break; // hard cap, same as the binary codec
                if (b is null) continue;

                ScribeBlockKindToken.TryParse(b.Kind, out var kind); // unknown/blank → Task (loose import)
                string text = ClipText(b.Text ?? string.Empty, kind);
                int targetQuantity = b.TargetQuantity is int q && q >= 1 ? q : 1; // block setter also clamps ≥ 1
                ScribeDate? date = ReadDate(b.Date);

                blocks.Add(new ScribeBlock(
                    kind,
                    text,
                    done: b.Done,
                    depth: b.Depth < 0 ? 0 : b.Depth,
                    assignedToUid: null,          // assignment is never imported (place-bound)
                    taskId: null,                 // fresh id → never pinned
                    targetItemCode: b.TargetItemCode,
                    targetQuantity: targetQuantity,
                    currentQuantity: 0,           // live/derived — recomputed from carried inventory
                    linkTarget: b.LinkTarget,
                    linkLabel: b.LinkLabel,
                    recipeSignature: b.RecipeSignature, // empty for non-Craft; Craft re-generates ingredients from it
                    linkDescription: b.LinkDescription,
                    extraInfo: b.ExtraInfo,
                    date: date,
                    repeat: date is null ? null : ReadRepeat(b)));
            }
        }

        string title = string.IsNullOrWhiteSpace(dto.Title) ? ScribeDocument.DefaultTitle : dto.Title!;
        if (title.Length > ScribeDocument.MaxTitleLength) title = title[..ScribeDocument.MaxTitleLength];

        var doc = new ScribeDocument { Title = title };
        doc.SetBlocks(blocks);
        document = doc;
        return true;
    }

    /// <summary>The block's date from its <c>date</c> value, or null when it is absent, not a string, or not
    /// a valid <c>Y-M-D</c>. Read as a raw element so a wrong-typed value never fails the whole import.</summary>
    private static ScribeDate? ReadDate(JsonElement? value) =>
        value is { ValueKind: JsonValueKind.String } element && ScribeDate.TryParse(element.GetString(), out var date)
            ? date
            : null;

    /// <summary>The <c>repeat</c> object: <c>every</c>, <c>unit</c> (day, month or year) and, for an end rule,
    /// <c>until</c> (<c>Y-M-D</c>) or <c>count</c>.</summary>
    private static JsonElement SerializeRepeat(ScribeRepeat rule)
    {
        var fields = new Dictionary<string, object>
        {
            ["every"] = rule.Interval,
            ["unit"] = rule.Unit.ToString().ToLowerInvariant(),
        };
        if (rule.End == ScribeRepeatEnd.OnDate) fields["until"] = rule.EndDate!.Value.ToString();
        if (rule.End == ScribeRepeatEnd.AfterCount) fields["count"] = rule.Remaining;
        return JsonSerializer.SerializeToElement(fields);
    }

    /// <summary>The block's rule from its <c>repeat</c> object, or from the older <c>repeatYearly: true</c>;
    /// null when absent or invalid. Read as raw elements so a wrong-typed value never fails the import.</summary>
    private static ScribeRepeat? ReadRepeat(BlockDto b)
    {
        if (b.Repeat is { ValueKind: JsonValueKind.Object } obj)
        {
            if (!obj.TryGetProperty("every", out var every) || every.ValueKind != JsonValueKind.Number
                || !every.TryGetInt32(out int interval)) return null;
            if (!obj.TryGetProperty("unit", out var unitText) || unitText.ValueKind != JsonValueKind.String) return null;
            if (!Enum.TryParse<ScribeRepeatUnit>(unitText.GetString(), ignoreCase: true, out var unit)
                || !Enum.IsDefined(unit)) return null;

            var end = ScribeRepeatEnd.Never;
            ScribeDate? endDate = null;
            int count = 0;
            if (obj.TryGetProperty("until", out var until))
            {
                end = ScribeRepeatEnd.OnDate;
                endDate = ReadDate(until);
            }
            else if (obj.TryGetProperty("count", out var countValue))
            {
                end = ScribeRepeatEnd.AfterCount;
                if (countValue.ValueKind != JsonValueKind.Number || !countValue.TryGetInt32(out count)) return null;
            }
            return ScribeRepeat.TryCreate(unit, interval, end, endDate, count, out var rule) ? rule : null;
        }
        return b.RepeatYearly is { ValueKind: JsonValueKind.True } ? ScribeRepeat.Yearly : null;
    }

    /// <summary>Clips over-long text to the same per-kind caps the binary codec enforces.</summary>
    private static string ClipText(string text, ScribeBlockKind kind)
    {
        int cap = kind == ScribeBlockKind.Task
            ? ScribeDocumentCodec.MaxTaskTextLength
            : ScribeDocumentCodec.MaxTextLength;
        return text.Length > cap ? text[..cap] : text;
    }

    private sealed class DocDto
    {
        public int V { get; set; }
        public string? Title { get; set; }
        public List<BlockDto>? Blocks { get; set; }
    }

    private sealed class BlockDto
    {
        public string? Kind { get; set; }
        public string? Text { get; set; }
        public bool Done { get; set; }
        public int Depth { get; set; }
        public string? TargetItemCode { get; set; }
        public int? TargetQuantity { get; set; }
        public string? LinkTarget { get; set; }
        public string? LinkLabel { get; set; }
        public string? LinkDescription { get; set; }
        public string? RecipeSignature { get; set; }
        public string? ExtraInfo { get; set; }
        public JsonElement? Date { get; set; }
        public JsonElement? RepeatYearly { get; set; }
        public JsonElement? Repeat { get; set; }
    }
}

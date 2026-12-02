using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle
using Gui.Widgets.Basic;         // Text, Padding
using Gui.Widgets.Framework;     // Widget
using Gui.Widgets.Layout;        // SizedBox, Padding
using Scribe.Core;
using Vintagestory.API.Common;   // IWorldAccessor
using Vintagestory.API.Config;   // Lang

namespace Scribe;

/// <summary>A dated task's chip, formatted by the dialog (where the world and the Date order live): the line of
/// text and the status that picks its color.</summary>
/// <param name="RepeatText">The cadence a repeating task's pill shows ("Daily", "Every 3 days"); null for a task that
/// does not repeat or is checked.</param>
internal readonly record struct ScribeRowChip(string Text, ScribeDateStatusKind Kind, string? RepeatText = null);

/// <summary>Builds the chip every surface shows for a dated task, so the wording, plurals and the date-only
/// rule for a checked task have one definition.</summary>
internal static class ScribeRowChips
{
    /// <summary>The chip for a task with <paramref name="date"/>, or null when it is undated or not completable.
    /// The status is relative to the world's today; <paramref name="reminding"/> recolours an upcoming chip, and
    /// <paramref name="statusOnly"/> drops the date from an unchecked task's chip (the HUD's short form).</summary>
    public static ScribeRowChip? For(IWorldAccessor world, ScribeDate? date, bool done, bool completable, ScribeDateOrder order,
        bool reminding = false, ScribeRepeat? repeat = null, bool statusOnly = false)
    {
        var shape = ScribeWorldCalendar.Shape(world);
        if (ScribeDateRules.Classify(date, done, completable, ScribeWorldCalendar.Today(world), shape) is not { } status)
            return null;

        var text = ScribeDateChipText.For(status, statusOnly);
        string formatted = ScribeWorldCalendar.Format(world, date!.Value, order);
        string line = text.StatusLangKey is null
            ? Lang.Get("scribe:" + text.TemplateLangKey, formatted)
            : Lang.Get("scribe:" + text.TemplateLangKey,
                Lang.Get("scribe:" + text.StatusLangKey, text.Count), formatted);
        // A reminding upcoming task wears the due-today colour; the text keeps saying how far off it is.
        var kind = reminding && status.Kind == ScribeDateStatusKind.Upcoming ? ScribeDateStatusKind.DueToday : status.Kind;
        string? pill = repeat is { } rule && status.Kind != ScribeDateStatusKind.Done ? PillText(rule) : null;
        return new ScribeRowChip(line, kind, pill);
    }

    private static string PillText(ScribeRepeat rule)
    {
        var text = ScribeRepeatPresets.PillText(rule);
        return Lang.Get("scribe:" + text.LangKey, text.Count);
    }

    /// <summary>The chip for a record or read-only preview that shows an assignment's due date: an Inbox or Sent
    /// History row, a staged row or a Task Notice row. Not gated by a dialog's date support; a <paramref name="done"/>
    /// row shows the date alone, dimmed.</summary>
    public static ScribeRowChip? ForDueDate(IWorldAccessor world, ScribeDate? date, bool done, ScribeDateOrder order) =>
        For(world, date, done, completable: true, order);
}

/// <summary>Builds the one steady line a read or editor row shows under its task text for a dated task. Always
/// returns a widget (an empty box without a chip) so the row's column keeps the same structure when a date is
/// added or removed and the text field beside it is never remounted.</summary>
internal static class ScribeDateChipView
{
    private const float SizeScale = 0.82f;
    private const float BottomGap = 2f;

    public static Widget Build(ScribeRowChip? chip, ScribeRowStyle style)
    {
        if (chip is not { } c) return new SizedBox(height: 0f);

        var textStyle = new TextStyle { Color = ScribeRowConstants.DateChipColor(c.Kind), SoftWrap = true };
        Widget line = ScribeTaskFont.OffsetWrap(style.TaskFontFamily, style.FontSize * SizeScale, new Text(c.Text, textStyle));
        if (c.RepeatText is { } repeat)
        {
            // The pill sits after the chip text, dropping to its own line when the row is too narrow for both.
            line = new Wrap(
                spacing: 6f,
                runSpacing: 2f,
                children: new Widget[]
                {
                    line,
                    ScribeRepeatPill.Build(repeat, style.FontSize * SizeScale * 0.85f, ScribeRowConstants.DateChipUpcoming,
                        outlined: false, fontFamily: style.TaskFontFamily),
                });
        }
        return new Padding(EdgeInsets.Only(left: style.FieldPadX, bottom: BottomGap), child: line);
    }
}

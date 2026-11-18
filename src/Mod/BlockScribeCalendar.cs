using Vintagestory.API.Common;

namespace Scribe;

/// <summary>
/// The Calendar block: a wall-mounted shared document block that mounts exactly like the Chalkboard
/// (<see cref="BlockScribeChalkboard"/>) and differs only in its name, hints, art and dialog.
/// </summary>
public sealed class BlockScribeCalendar : BlockScribeChalkboard
{
    protected override string InteractionsCacheKey => "scribeCalendarBlockInteractions";

    protected override string OpenHintLangCode => "scribe:blockhelp-scribecalendar-open";

    protected override string EditHintLangCode => "scribe:blockhelp-scribecalendar-edit";
}

using Vintagestory.API.Client;
using Vintagestory.API.MathTools;

namespace Scribe;

/// <summary>
/// The Calendar block's dialog: the Chalkboard's dialog (theme, layout, nav buttons) as the base for the
/// Calendar view.
/// </summary>
public sealed class GuiDialogScribeCalendar : GuiDialogScribeChalkboard
{
    public GuiDialogScribeCalendar(BlockPos pos, IScribeDocumentHost host, ICoreClientAPI capi)
        : base(pos, host, capi)
    {
    }
}

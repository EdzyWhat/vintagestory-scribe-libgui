using System;
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, BuildContext
using Gui.Widgets.Input;         // GestureDetector

namespace Scribe;

/// <summary>
/// Wraps a dialog's resting title so a right-click on it opens the dialog's context menu. The title registers with
/// the <see cref="ScribeRowMenuHost"/> under <see cref="Guid.Empty"/>, which is how the menu finds it to anchor to.
/// Presses with any other button pass through untouched.
/// </summary>
internal sealed class ScribeTitleMenuTarget : StatefulWidget
{
    public ScribeTitleMenuTarget(ScribeRowMenuHost menuHost, Widget child)
    {
        MenuHost = menuHost;
        Child = child;
    }

    public ScribeRowMenuHost MenuHost { get; }
    public Widget Child { get; }

    public override State CreateState() => new ScribeTitleMenuTargetState();
}

internal sealed class ScribeTitleMenuTargetState : State<ScribeTitleMenuTarget>
{
    private readonly ScribeRowMenuAnchor menu = new();

    public override void InitState()
    {
        base.InitState();
        menu.Mount(Widget.MenuHost, Guid.Empty, () => Element?.RenderObject);
    }

    public override void UpdateWidget(ScribeTitleMenuTarget oldWidget)
    {
        base.UpdateWidget(oldWidget);
        menu.Update(Widget.MenuHost, Guid.Empty);
    }

    public override void Dispose()
    {
        menu.Unmount();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) =>
        menu.Wrap(new GestureDetector(
            onPress: e =>
            {
                if (menu.Secondary(e, context)) e.Handled = true;
            },
            child: Widget.Child));
}

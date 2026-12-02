using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle
using Gui.Widgets.Basic;         // Text
using Gui.Widgets.Framework;     // Widget
using Gui.Widgets.Layout;        // Row
using Gui.Widgets.Painting;      // BoxStyle, Container
using OpenTK.Mathematics;
using Scribe.Core;

namespace Scribe;

/// <summary>
/// The small pill a repeating task wears beside its date chip: a loop arrow and the cadence ("Daily",
/// "Every 3 days"). The loop is a texture icon, not a Unicode arrow, since no font on Linux reliably carries it.
/// </summary>
internal static class ScribeRepeatPill
{
    private const float IconScale = 1.0f;

    /// <summary>The pill for <paramref name="text"/> at <paramref name="fontSize"/>. A filled pill (a faint tint of
    /// <paramref name="color"/>) suits the dialogs; an outlined one (a border and no fill) suits the HUD, which
    /// draws straight over the world.</summary>
    public static Widget Build(string text, float fontSize, Vector4 color, bool outlined, string? fontFamily = null)
    {
        var textStyle = new TextStyle { FontSize = fontSize, Color = color };
        if (fontFamily is not null) textStyle = textStyle with { FontFamily = fontFamily };

        Widget label = fontFamily is null
            ? new Text(text, textStyle)
            : ScribeTaskFont.OffsetWrap(fontFamily, fontSize, new Text(text, textStyle));

        return new Container(
            style: new BoxStyle
            {
                Color = outlined ? default : color with { W = color.W * 0.18f },
                BorderColor = outlined ? color with { W = color.W * 0.8f } : default,
                BorderThickness = outlined ? 1f : 0f,
                CornerRadius = new Vector4(fontSize),
                Padding = EdgeInsets.Symmetric(1f, fontSize * 0.5f),
            },
            child: new Row(
                spacing: fontSize * 0.3f,
                crossAxisAlignment: CrossAxisAlignment.Center,
                mainAxisSize: MainAxisSize.Min,
                children: new Widget[] { new ScribeVsIconGlyph("scribeloop", fontSize * IconScale, color), label }));
    }
}

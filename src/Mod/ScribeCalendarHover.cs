using System;
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle
using Gui.Widgets.Basic;         // Text, Container
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, BuildContext, ColorScheme
using Gui.Widgets.Input;         // GestureDetector, MouseRegion
using Gui.Widgets.Layout;        // Center, SizedBox
using Gui.Widgets.Painting;      // BoxStyle
using OpenTK.Mathematics;        // Vector4

namespace Scribe;

/// <summary>
/// Builds its child from whether the pointer is over it. The flag lives in the state object, so it survives the
/// dialog's rebuilds without the pointer moving. A tap handler passed here is placed inside the hover region:
/// the dispatcher gives a click only to the innermost widget that handles pointer events, so a hover region
/// inside a detector would take the click and the detector would never see it.
/// </summary>
internal sealed class ScribeHoverBuilder : StatefulWidget
{
    public ScribeHoverBuilder(Func<bool, Widget> builder, Action? onTap = null, Gui.Widgets.Framework.Key? key = null) : base(key)
    {
        Builder = builder;
        OnTap = onTap;
    }

    public Func<bool, Widget> Builder { get; }
    public Action? OnTap { get; }

    public override State CreateState() => new ScribeHoverBuilderState();
}

internal sealed class ScribeHoverBuilderState : State<ScribeHoverBuilder>
{
    private bool hovered;

    public override Widget Build(BuildContext context) =>
        new MouseRegion(
            onEnter: _ => { if (!hovered) SetState(() => hovered = true); },
            onExit: _ => { if (hovered) SetState(() => hovered = false); },
            child: Widget.OnTap is { } tap
                ? new GestureDetector(onTap: _ => tap(), child: Widget.Builder(hovered))
                : Widget.Builder(hovered));
}

/// <summary>Colors the calendar's hover feedback shares.</summary>
internal static class ScribeCalendarHover
{
    /// <summary>How far a hovered day box or cell fill moves toward the text color.</summary>
    public const float FillBlend = 0.08f;

    /// <summary>Opacity of the circle behind a hovered arrow.</summary>
    public const float ArrowCircleAlpha = 0.12f;

    /// <summary><paramref name="under"/> moved <paramref name="amount"/> of the way toward <paramref name="over"/>, keeping its alpha.</summary>
    public static Vector4 Blend(Vector4 under, Vector4 over, float amount) =>
        new(under.X + (over.X - under.X) * amount,
            under.Y + (over.Y - under.Y) * amount,
            under.Z + (over.Z - under.Z) * amount,
            under.W);

    /// <summary>Hovered text takes the full accent color, whatever its resting color or opacity.</summary>
    public static Vector4 Text(ColorScheme colors, Vector4 resting, bool hovered) =>
        hovered ? colors.Primary : resting;

    public static Vector4 Fill(ColorScheme colors, Vector4 resting, bool hovered) =>
        hovered ? Blend(resting, colors.OnSurface, FillBlend) : resting;
}

/// <summary>
/// A previous or next arrow: just its glyph at rest, a circle of low opacity behind it while hovered. The
/// square is sized from the font so two side by side take about half the width of two solid buttons.
/// </summary>
internal sealed class ScribeCalendarArrow : StatelessWidget
{
    public ScribeCalendarArrow(string glyph, float fontSize, Action onTap)
    {
        Glyph = glyph;
        FontSize = fontSize;
        OnTap = onTap;
    }

    public string Glyph { get; }
    public float FontSize { get; }
    public Action OnTap { get; }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;
        float side = FontSize * 1.6f;
        return new ScribeHoverBuilder(
            onTap: OnTap,
            builder: hovered => new SizedBox(
                width: side,
                height: side,
                child: new Container(
                    style: hovered
                        ? new BoxStyle { Color = colors.OnSurface with { W = ScribeCalendarHover.ArrowCircleAlpha }, CornerRadius = new Vector4(side / 2f) }
                        : new BoxStyle(),
                    child: new Center(child: new Text(Glyph, new TextStyle
                    {
                        FontSize = FontSize,
                        Color = colors.OnSurface,
                        FontFamily = ScribeTaskFont.ButtonFamily,
                    })))));
    }
}

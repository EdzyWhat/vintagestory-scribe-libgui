using System;
using System.Collections.Generic;
using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, FontWeight
using Gui.Widgets.Basic;         // Text, Container, Button
using Gui.Widgets.Events;        // KeyboardEvent
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, BuildContext, ColorScheme
using Gui.Widgets.Input;         // TextField, TextEditingController, FocusNode, GestureDetector
using Gui.Widgets.Layout;        // Column, Row, Expanded, Center, SizedBox, Padding
using Gui.Widgets.Painting;      // BoxStyle
using OpenTK.Mathematics;        // Vector4
using Scribe.Core;
using Vintagestory.API.Client;   // GlKeys
using Vintagestory.API.Config;   // Lang

namespace Scribe;

/// <summary>
/// The Calendar's "new task on this day" popup: a card titled with the date over a clear click-away layer, holding one text
/// field with Cancel, Create and a caret. Enter creates, Escape and a click outside the card cancel; blank text does
/// nothing. The field takes focus when the popup opens. The caret lists Tracker, Link and Craft; choosing one calls
/// <c>onArm</c> and the card then shows a line telling the player to pick an item in the Handbook, with only Cancel,
/// until the owner closes the popup.
/// </summary>
internal sealed class ScribeCalendarCreatePopup : StatefulWidget
{
    public ScribeCalendarCreatePopup(string title, ScribeRowStyle style, Action<string> onCreate, Action onCancel,
        Action<ScribeAddKind> onArm, bool armed)
    {
        Title = title;
        Style = style;
        OnCreate = onCreate;
        OnCancel = onCancel;
        OnArm = onArm;
        Armed = armed;
    }

    public string Title { get; }
    public ScribeRowStyle Style { get; }
    public Action<string> OnCreate { get; }
    public Action OnCancel { get; }

    /// <summary>Chooses a kind from the caret (Tracker, Link or Craft).</summary>
    public Action<ScribeAddKind> OnArm { get; }

    /// <summary>True once a caret entry was chosen: the card waits for a Handbook pick instead of offering the field.</summary>
    public bool Armed { get; }

    public override State CreateState() => new ScribeCalendarCreatePopupState();
}

internal sealed class ScribeCalendarCreatePopupState : State<ScribeCalendarCreatePopup>
{
    private const float CardWidth = 260f;

    private readonly TextEditingController controller = new("");
    private readonly FocusNode focusNode = new();
    private bool menuOpen;

    private static readonly ScribeAddKind[] CaretKinds = { ScribeAddKinds.Tracker, ScribeAddKinds.Link, ScribeAddKinds.Craft };

    public override void InitState()
    {
        base.InitState();
        focusNode.Owner = Element;
        focusNode.RequestFocus();
    }

    public override void Dispose()
    {
        focusNode.Dispose();
        controller.Dispose();
        base.Dispose();
    }

    private void ToggleMenu() => SetState(() => menuOpen = !menuOpen);

    private void Arm(ScribeAddKind kind)
    {
        menuOpen = false;
        Widget.OnArm(kind);
    }

    private void Create()
    {
        string text = controller.Text.Trim();
        if (text.Length == 0) return;
        Widget.OnCreate(text);
    }

    private void OnFieldKeyDown(KeyboardEvent e)
    {
        if (controller.Text.Length >= ScribeDocumentCodec.MaxTaskTextLength
            && !e.Ctrl && e.KeyCode is not ((int)GlKeys.BackSpace or (int)GlKeys.Delete
                or (int)GlKeys.Left or (int)GlKeys.Right or (int)GlKeys.Home or (int)GlKeys.End))
        {
            e.Handled = true;
        }
        if (e.KeyCode is (int)GlKeys.Enter or (int)GlKeys.KeypadEnter)
        {
            Create();
            e.Handled = true;
        }
        else if (e.KeyCode == (int)GlKeys.Escape)
        {
            Widget.OnCancel();
            e.Handled = true;
        }
    }

    private Widget[] BuildCardChildren(TextStyle titleStyle, TextStyle buttonText, TextStyle fieldStyle,
        ColorScheme colors, float font)
    {
        var cancel = new Button(child: new Text(Lang.Get("scribe:calendar-create-cancel"), buttonText),
            onTap: _ => Widget.OnCancel());

        if (Widget.Armed)
        {
            return new Widget[]
            {
                new Text(Widget.Title, titleStyle),
                new Text(Lang.Get("scribe:calendar-create-handbook-hint"),
                    new TextStyle { FontSize = font, Color = colors.OnSurface, FontFamily = Widget.Style.TaskFontFamily, SoftWrap = true }),
                new Row(
                    spacing: 6f,
                    crossAxisAlignment: CrossAxisAlignment.Center,
                    mainAxisAlignment: MainAxisAlignment.End,
                    mainAxisSize: MainAxisSize.Max,
                    children: new Widget[] { cancel }),
            };
        }

        const float caretGlyph = 14f;
        var caret = new Button(
            child: new SizedBox(width: caretGlyph, height: caretGlyph, child: new Center(child: new ScribeVsIconGlyph(
                menuOpen ? "scribetriangleup" : "scribetriangledown", caretGlyph, colors.OnPrimary))),
            onTap: _ => ToggleMenu());

        var children = new List<Widget>
        {
            new Text(Widget.Title, titleStyle),
            new TextField(
                controller,
                focusNode,
                new TextFieldStyle
                {
                    Height = font * 2f,
                    FillColor = colors.SurfaceHigh with { W = 1f },
                    BorderColor = colors.Border,
                    BorderThickness = 1f,
                    TextStyle = fieldStyle,
                },
                onKeyDown: OnFieldKeyDown),
            new Row(
                spacing: 6f,
                crossAxisAlignment: CrossAxisAlignment.Center,
                mainAxisAlignment: MainAxisAlignment.End,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[]
                {
                    cancel,
                    new Button(child: new Text(Lang.Get("scribe:calendar-create-confirm"), buttonText),
                        onTap: _ => Create()),
                    caret,
                }),
        };
        if (menuOpen)
        {
            foreach (var kind in CaretKinds)
            {
                children.Add(new Button(child: new Text(Lang.Get(kind.LabelLangKey), buttonText),
                    onTap: _ => Arm(kind)));
            }
        }
        return children.ToArray();
    }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;
        float font = Widget.Style.FontSize;
        var titleStyle = new TextStyle
        {
            FontSize = font,
            Weight = FontWeight.Bold,
            Color = colors.OnSurface,
            FontFamily = ScribeTaskFont.ButtonFamily,
            SoftWrap = true,
        };
        var buttonText = new TextStyle { FontSize = 14f, Color = colors.OnPrimary, FontFamily = ScribeTaskFont.ButtonFamily };
        var fieldStyle = new TextStyle { FontSize = font, Color = colors.OnSurface, FontFamily = Widget.Style.TaskFontFamily };

        Widget card = new GestureDetector(
            onTap: _ => { },   // a click on the card must not reach the click-away layer and cancel
            child: new SizedBox(
                width: CardWidth,
                child: new Container(
                    style: new BoxStyle
                    {
                        Color = colors.Surface with { W = 1f },
                        CornerRadius = new Vector4(6f),
                        BorderThickness = 2f,
                        BorderColor = colors.Border,
                        Padding = EdgeInsets.All(10f),
                    },
                    child: new Column(
                        spacing: 8f,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        mainAxisSize: MainAxisSize.Min,
                        children: BuildCardChildren(titleStyle, buttonText, fieldStyle, colors, font)))));

        return new GestureDetector(
            onTap: _ => Widget.OnCancel(),
            child: new Container(
                // Visually clear; the near-zero alpha keeps the area hit-testable so an outside click cancels.
                style: new BoxStyle { Color = new Vector4(0f, 0f, 0f, 0.01f) },
                child: new Center(child: card)));
    }
}

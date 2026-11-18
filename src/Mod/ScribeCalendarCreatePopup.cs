using System;
using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, FontWeight
using Gui.Widgets.Basic;         // Text, Container, Button
using Gui.Widgets.Events;        // KeyboardEvent
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, BuildContext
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
/// field with Create and Cancel. Enter creates, Escape and a click outside the card cancel; blank text does nothing.
/// The field takes focus when the popup opens.
/// </summary>
internal sealed class ScribeCalendarCreatePopup : StatefulWidget
{
    public ScribeCalendarCreatePopup(string title, ScribeRowStyle style, Action<string> onCreate, Action onCancel)
    {
        Title = title;
        Style = style;
        OnCreate = onCreate;
        OnCancel = onCancel;
    }

    public string Title { get; }
    public ScribeRowStyle Style { get; }
    public Action<string> OnCreate { get; }
    public Action OnCancel { get; }

    public override State CreateState() => new ScribeCalendarCreatePopupState();
}

internal sealed class ScribeCalendarCreatePopupState : State<ScribeCalendarCreatePopup>
{
    private const float CardWidth = 260f;

    private readonly TextEditingController controller = new("");
    private readonly FocusNode focusNode = new();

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
                        children: new Widget[]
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
                                    new Button(child: new Text(Lang.Get("scribe:calendar-create-cancel"), buttonText),
                                        onTap: _ => Widget.OnCancel()),
                                    new Button(child: new Text(Lang.Get("scribe:calendar-create-confirm"), buttonText),
                                        onTap: _ => Create()),
                                }),
                        }))));

        return new GestureDetector(
            onTap: _ => Widget.OnCancel(),
            child: new Container(
                // Visually clear; the near-zero alpha keeps the area hit-testable so an outside click cancels.
                style: new BoxStyle { Color = new Vector4(0f, 0f, 0f, 0.01f) },
                child: new Center(child: card)));
    }
}

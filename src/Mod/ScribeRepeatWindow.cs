using System;
using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, FontWeight
using Gui.Widgets.Basic;         // Text, Container, Button
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, BuildContext, ColorScheme
using Gui.Widgets.Input;         // GestureDetector
using Gui.Widgets.Layout;        // Column, Row, Expanded, SizedBox
using Gui.Widgets.Painting;      // BoxStyle
using OpenTK.Mathematics;        // Vector4
using Scribe.Core;
using Vintagestory.API.Config;   // Lang

namespace Scribe;

/// <summary>
/// The Custom repeat window: "Repeat every" a number and a unit, and an Ends group (Never, On a date with the date
/// stepper shown inline, After N occurrences), with Cancel and Apply. It edits a <see cref="ScribeRepeatDraft"/>
/// the host owns; <see cref="ScribeRowMenuHost"/> places it as an overlay beside the row. An On a date end before
/// the task's own date is refused with a message and the window stays open.
/// </summary>
internal sealed class ScribeRepeatWindow : StatefulWidget
{
    public ScribeRepeatWindow(
        ScribeRepeatDraft draft, ScribeDate taskDate, ScribeDate today, IScribeCalendarShape shape,
        ColorScheme colors, ButtonStyle buttonStyle, ScribeAmbientLightSampler.Shade shade,
        Func<ScribeDate, string> formatDate, Action<ScribeRepeat> onApply, Action onCancel, Action onChanged)
    {
        Draft = draft;
        TaskDate = taskDate;
        Today = today;
        Shape = shape;
        Colors = colors;
        ButtonStyle = buttonStyle;
        Shade = shade;
        FormatDate = formatDate;
        OnApply = onApply;
        OnCancel = onCancel;
        OnChanged = onChanged;
    }

    public ScribeRepeatDraft Draft { get; }
    public ScribeDate TaskDate { get; }
    public ScribeDate Today { get; }
    public IScribeCalendarShape Shape { get; }
    public ColorScheme Colors { get; }
    public ButtonStyle ButtonStyle { get; }
    public ScribeAmbientLightSampler.Shade Shade { get; }
    /// <summary>The end date as the player's Date order shows it.</summary>
    public Func<ScribeDate, string> FormatDate { get; }
    public Action<ScribeRepeat> OnApply { get; }
    public Action OnCancel { get; }

    /// <summary>Runs after an edit that changes what the host shows around the window.</summary>
    public Action OnChanged { get; }

    /// <summary>The window's fixed width.</summary>
    internal const float Width = 290f;

    /// <summary>The window's approximate height, used to decide whether it opens above or below its row.</summary>
    internal const float EstimatedHeight = 230f;

    public override State CreateState() => new ScribeRepeatWindowState();
}

internal sealed class ScribeRepeatWindowState : State<ScribeRepeatWindow>
{
    private const float Spacing = 8f;
    private bool endBeforeTask;
    private ScribeDatePickerModel? pickerModel;

    public override Widget Build(BuildContext context)
    {
        var colors = Widget.Colors;
        var draft = Widget.Draft;
        var label = new TextStyle { FontSize = 14, Color = colors.OnSurface, FontFamily = ScribeTaskFont.ButtonFamily, SoftWrap = false };
        var buttonText = new TextStyle { FontSize = 14, Color = colors.OnPrimary, FontFamily = ScribeTaskFont.ButtonFamily };
        var actionButton = Widget.ButtonStyle with { Padding = EdgeInsets.Symmetric(4f, 12f) };
        var chipButton = Widget.ButtonStyle with { Padding = EdgeInsets.Symmetric(3f, 9f) };

        Widget Chip(string key, bool selected, Action onTap) => new Button(
            child: new Text(Lang.Get(key), selected ? buttonText : buttonText with { Color = colors.OnSurface }),
            variant: selected ? ButtonVariant.Primary : ButtonVariant.Secondary,
            style: chipButton,
            onTap: _ => { onTap(); SetState(() => endBeforeTask = false); });

        Widget Number(int value, Action<int> set) => new SizedBox(
            width: 92f,
            child: new ScribeNumericField(
                initialValue: value,
                step: 1,
                onChanged: v => set((int)MathF.Round(v)),
                style: new BoxStyle { Height = 30f, Width = 92f },
                clamp: v => ScribeRepeatDraft.ClampNumber(((int)MathF.Round(v)).ToString(), value),
                textStyle: label,
                focusBorderColor: colors.Primary,
                colorScheme: colors));

        var children = new System.Collections.Generic.List<Widget>
        {
            new Text(Lang.Get("scribe:scribe-repeat-window-title"), label with { Weight = FontWeight.Bold }),
            new Row(
                spacing: Spacing,
                crossAxisAlignment: CrossAxisAlignment.Center,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[]
                {
                    new Text(Lang.Get("scribe:scribe-repeat-every"), label),
                    Number(draft.Interval, v => draft.Interval = v),
                }),
            new Row(
                spacing: 6f,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[]
                {
                    Chip("scribe:scribe-repeat-unit-day", draft.Unit == ScribeRepeatUnit.Day, () => draft.Unit = ScribeRepeatUnit.Day),
                    Chip("scribe:scribe-repeat-unit-month", draft.Unit == ScribeRepeatUnit.Month, () => draft.Unit = ScribeRepeatUnit.Month),
                    Chip("scribe:scribe-repeat-unit-year", draft.Unit == ScribeRepeatUnit.Year, () => draft.Unit = ScribeRepeatUnit.Year),
                }),
            new Text(Lang.Get("scribe:scribe-repeat-ends"), label),
            new Row(
                spacing: 6f,
                crossAxisAlignment: CrossAxisAlignment.Center,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[]
                {
                    Chip("scribe:scribe-repeat-end-never", draft.End == ScribeRepeatEnd.Never, () => draft.End = ScribeRepeatEnd.Never),
                }),
            new Row(
                spacing: 6f,
                crossAxisAlignment: CrossAxisAlignment.Center,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[]
                {
                    Chip("scribe:scribe-repeat-end-date", draft.End == ScribeRepeatEnd.OnDate, () =>
                    {
                        draft.End = ScribeRepeatEnd.OnDate;
                        if (!draft.PickerOpen) TogglePicker();
                    }),
                    // The chosen date, shown only while the end is "On date".
                    draft.End == ScribeRepeatEnd.OnDate
                        ? new Button(
                            child: new Text(Widget.FormatDate(draft.EndDate), buttonText with { Color = colors.OnSurface }),
                            variant: ButtonVariant.Secondary,
                            style: chipButton,
                            onTap: _ => TogglePicker())
                        : new SizedBox(),
                }),
        };

        if (draft.PickerOpen && pickerModel is not null)
        {
            children.Add(new ScribeDatePickerPanel(
                pickerModel, Widget.Colors, Widget.ButtonStyle, Widget.Today,
                onSet: () =>
                {
                    draft.EndDate = pickerModel.ToDate();
                    draft.End = ScribeRepeatEnd.OnDate;
                    draft.PickerOpen = false;
                    SetState(() => endBeforeTask = false);
                },
                onCancel: () => SetState(() => draft.PickerOpen = false),
                shade: Widget.Shade));
        }

        children.Add(new Row(
            spacing: 6f,
            crossAxisAlignment: CrossAxisAlignment.Center,
            mainAxisSize: MainAxisSize.Max,
            children: new Widget[]
            {
                Chip("scribe:scribe-repeat-end-after", draft.End == ScribeRepeatEnd.AfterCount, () => draft.End = ScribeRepeatEnd.AfterCount),
                Number(draft.Count, v => draft.Count = v),
                new Text(Lang.Get("scribe:scribe-repeat-occurrences"), label),
            }));

        if (endBeforeTask)
        {
            children.Add(new Text(Lang.Get("scribe:scribe-repeat-end-before-task"),
                label with { Color = colors.Error, SoftWrap = true }));
        }

        children.Add(new Row(
            spacing: 6f,
            mainAxisAlignment: MainAxisAlignment.End,
            mainAxisSize: MainAxisSize.Max,
            children: new Widget[]
            {
                new Button(child: new Text(Lang.Get("scribe:scribe-repeat-cancel"), buttonText), style: actionButton,
                    onTap: _ => Widget.OnCancel()),
                new Button(child: new Text(Lang.Get("scribe:scribe-repeat-apply"), buttonText), style: actionButton,
                    onTap: _ => Apply()),
            }));

        var shade = Widget.Shade;
        // The window takes every press so one on its margin never reaches the menu's barrier behind it.
        return new SizedBox(
            width: ScribeRepeatWindow.Width,
            child: new ScribeGlobalTint(
                new GestureDetector(
                    onPress: _ => { },
                    child: new Container(
                        style: new BoxStyle
                        {
                            Color = colors.SurfaceHigh with { W = 1f },
                            BorderColor = colors.OnSurface with { W = 0.35f },
                            BorderThickness = 1f,
                            CornerRadius = new Vector4(6f),
                            Padding = EdgeInsets.All(10f),
                        },
                        child: new Column(
                            spacing: Spacing,
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            mainAxisSize: MainAxisSize.Min,
                            children: children))),
                brightness: shade.Brightness,
                tintR: shade.TintR,
                tintG: shade.TintG,
                tintB: shade.TintB));
    }

    private void TogglePicker()
    {
        var draft = Widget.Draft;
        if (draft.PickerOpen)
        {
            SetState(() => draft.PickerOpen = false);
            return;
        }
        pickerModel = new ScribeDatePickerModel(Widget.Shape, draft.EndDate);
        SetState(() => draft.PickerOpen = true);
    }

    private void Apply()
    {
        if (!Widget.Draft.TryBuild(Widget.TaskDate, Widget.Shape, out var rule, out bool before))
        {
            SetState(() => endBeforeTask = before);
            return;
        }
        Widget.OnApply(rule);
    }
}

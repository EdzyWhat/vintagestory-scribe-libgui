using System;
using System.Collections.Generic;
using System.Linq;
using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, FontWeight, TextOverflow
using Gui.Widgets.Basic;         // Text, RichText, Container, Button
using Gui.Widgets.Events;        // PointerEvent
using Gui.Widgets.Framework;     // Widget, StatelessWidget, StatefulWidget, State, BuildContext, ColorScheme, ValueKey
using Gui.Widgets.Gestures;      // ScrollController
using Gui.Widgets.Input;         // GestureDetector, MouseRegion
using Gui.Widgets.Layout;        // Column, Row, Expanded, Padding, SizedBox, Center, Wrap, Stack, Positioned
using Gui.Widgets.Painting;      // BoxStyle
using Gui.Widgets.Scroll;        // Scrollbar, SingleChildScrollView
using Gui.Widgets.Spans;         // TextSpan
using OpenTK.Mathematics;        // Vector4
using Scribe.Core;
using Vintagestory.API.Config;   // Lang
using SkiaSharp;                 // SKBitmap

namespace Scribe;

/// <summary>
/// The Calendar view: a filterable, date-ordered task list on the left and one month of day boxes on the
/// right. A display of snapshots the dialog resolved (<see cref="ScribeReadRowData"/> per block, the Core month
/// model and list order), so it holds no game API. The list reuses the read view's row widget, so checkboxes,
/// pins, chips and the row menu behave exactly as in a Lectern's read view. In a day box a left-click on the
/// number or a task filters the list to that day, a left-click on the rest of the box asks to create a task
/// there, and right-click on a task opens the row menu.
/// </summary>
internal sealed class ScribeCalendarContent : StatelessWidget
{
    /// <summary>The fewest task lines a day box shows, counting the "+N more" line.</summary>
    public const int MinDayBoxLines = 3;

    public ScribeCalendarContent(
        IReadOnlyList<ScribeReadRowData> rows,
        IReadOnlyList<int> listOrder,
        IReadOnlyDictionary<ScribeCalendarFilter, int> filterCounts,
        ScribeCalendarFilter? activeFilter,
        Action<ScribeCalendarFilter> onFilterChanged,
        ScribeCalendarMonth month,
        string monthTitle,
        Action onPreviousMonth,
        Action onNextMonth,
        Action onToday,
        Action<Guid> onToggleTask,
        Action<Guid> onTogglePinned,
        Action<Guid> onOpenLink,
        ScribeRowStyle style,
        ScrollController listScroll,
        ScribeAmbientLightSampler.Shade currentShade,
        SKBitmap? assignedStampBitmap,
        SKBitmap? externalStampBitmap,
        bool readOnly,
        bool showSubtitleRow,
        ScribeRowMenuHost rowMenu,
        float gridHeight,
        int? selectedDay,
        Action<int> onDayFilter,
        Action<int> onDayCreate,
        string? createTitle,
        Action<string> onCreateSubmit,
        Action onCreateCancel,
        Action<ScribeAddKind> onCreateArm,
        bool createArmed,
        Action onYear,
        Widget? yearPane,
        string? dayPillLabel,
        Action onClearDay)
    {
        DayPillLabel = dayPillLabel;
        OnClearDay = onClearDay;
        OnYear = onYear;
        YearPane = yearPane;
        SelectedDay = selectedDay;
        OnDayFilter = onDayFilter;
        OnDayCreate = onDayCreate;
        CreateTitle = createTitle;
        OnCreateSubmit = onCreateSubmit;
        OnCreateCancel = onCreateCancel;
        OnCreateArm = onCreateArm;
        CreateArmed = createArmed;
        GridHeight = gridHeight;
        Rows = rows;
        ListOrder = listOrder;
        FilterCounts = filterCounts;
        ActiveFilter = activeFilter;
        OnFilterChanged = onFilterChanged;
        Month = month;
        MonthTitle = monthTitle;
        OnPreviousMonth = onPreviousMonth;
        OnNextMonth = onNextMonth;
        OnToday = onToday;
        OnToggleTask = onToggleTask;
        OnTogglePinned = onTogglePinned;
        OnOpenLink = onOpenLink;
        Style = style;
        ListScroll = listScroll;
        CurrentShade = currentShade;
        AssignedStampBitmap = assignedStampBitmap;
        ExternalStampBitmap = externalStampBitmap;
        ReadOnly = readOnly;
        ShowSubtitleRow = showSubtitleRow;
        RowMenu = rowMenu;
    }

    /// <summary>One snapshot per listed block, in document order; <see cref="ListOrder"/> and the month's day
    /// indices point into it.</summary>
    public IReadOnlyList<ScribeReadRowData> Rows { get; }
    public IReadOnlyList<int> ListOrder { get; }
    public IReadOnlyDictionary<ScribeCalendarFilter, int> FilterCounts { get; }
    public ScribeCalendarFilter? ActiveFilter { get; }
    public Action<ScribeCalendarFilter> OnFilterChanged { get; }
    public ScribeCalendarMonth Month { get; }
    public string MonthTitle { get; }
    public Action OnPreviousMonth { get; }
    public Action OnNextMonth { get; }
    public Action OnToday { get; }
    public Action<Guid> OnToggleTask { get; }
    public Action<Guid> OnTogglePinned { get; }
    public Action<Guid> OnOpenLink { get; }
    public ScribeRowStyle Style { get; }
    public ScrollController ListScroll { get; }
    public ScribeAmbientLightSampler.Shade CurrentShade { get; }
    public SKBitmap? AssignedStampBitmap { get; }
    public SKBitmap? ExternalStampBitmap { get; }
    public bool ReadOnly { get; }
    public bool ShowSubtitleRow { get; }
    public ScribeRowMenuHost RowMenu { get; }

    /// <summary>The day of the viewed month the list is filtered to, if any; its box is highlighted.</summary>
    /// <summary>The selected day's date as the pill shows it; null when no day is selected.</summary>
    public string? DayPillLabel { get; }

    public Action OnClearDay { get; }

    public int? SelectedDay { get; }

    /// <summary>Called with a day number when its number or one of its tasks is tapped.</summary>
    public Action<int> OnDayFilter { get; }

    /// <summary>Called with a day number when the empty part of its box is tapped.</summary>
    public Action<int> OnDayCreate { get; }

    /// <summary>The create popup's title (the date) while it is open, else null.</summary>
    public string? CreateTitle { get; }

    /// <summary>Called with the entered text when the create popup's Create is chosen.</summary>
    public Action<string> OnCreateSubmit { get; }

    public Action OnCreateCancel { get; }

    /// <summary>The create popup's caret choice (Tracker, Link or Craft).</summary>
    public Action<ScribeAddKind> OnCreateArm { get; }

    /// <summary>True while the popup waits for a Handbook pick.</summary>
    public bool CreateArmed { get; }

    /// <summary>Called when the Year button is chosen.</summary>
    public Action OnYear { get; }

    /// <summary>The year view that replaces the month view while it shows, or null for the month view.</summary>
    public Widget? YearPane { get; }

    /// <summary>The estimated height the month grid has to fill.</summary>
    public float GridHeight { get; }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;

        Widget body = new Row(
            spacing: 8f,
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            mainAxisSize: MainAxisSize.Max,
            children: new Widget[]
            {
                new Expanded(flex: 5, child: BuildListPane(colors)),
                new Expanded(flex: 6, child: YearPane ?? BuildMonthPane(colors)),
            });

        var header = ScribeTabHeader.Build(colors, Style,
            "scribe:calendar-view-label", "scribe:calendar-view-subtitle", ShowSubtitleRow);

        Widget content = new Padding(
            EdgeInsets.Ltrb(10, 4, 10, 10),
            child: new Column(
                spacing: 0,
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[] { header, new Expanded(child: new Padding(EdgeInsets.Only(top: 8f), child: body)) }));

        if (CreateTitle is { } title)
        {
            content = new Stack(children: new Widget[]
            {
                content,
                new Positioned(left: 0f, right: 0f, top: 0f, bottom: 0f,
                    child: new ScribeCalendarCreatePopup(title, Style, OnCreateSubmit, OnCreateCancel, OnCreateArm, CreateArmed)),
            });
        }

        return ScribeTextDefaults.Wrap(Style.TaskFontFamily, Style.FontSize, content);
    }

    // ---- left: filters and the task list ----

    private Widget BuildListPane(ColorScheme colors)
    {
        var pillList = ScribeCalendarFilterRules.All.Select(f => BuildFilterPill(f, colors)).ToList();
        if (DayPillLabel is { } dayLabel) pillList.Add(BuildDayPill(dayLabel, colors));
        var pills = new Wrap(spacing: 5f, runSpacing: 5f, children: pillList);

        Widget list;
        if (ListOrder.Count == 0)
        {
            list = new Center(child: new Text(
                Lang.Get("scribe:calendar-empty"),
                new TextStyle { Color = colors.OnSurfaceVariant, SoftWrap = true, Align = TextAlignment.Center }));
        }
        else
        {
            var children = new List<Widget>();
            bool undatedHeaderAdded = false;
            foreach (int index in ListOrder)
            {
                var row = Rows[index];
                // The Undated section starts at the first listed block without a date chip's date; under the
                // Undated filter itself every row is undated, so no header repeats the pill.
                bool undated = row.Chip is null;
                if (undated && !undatedHeaderAdded && ActiveFilter != ScribeCalendarFilter.Undated && children.Count > 0)
                {
                    children.Add(BuildUndatedHeader(colors));
                    undatedHeaderAdded = true;
                }
                children.Add(new ScribeReadRow(row, OnToggleTask, OnTogglePinned, OnOpenLink, Style,
                    readOnly: ReadOnly, currentShade: CurrentShade,
                    assignedStampBitmap: AssignedStampBitmap, externalStampBitmap: ExternalStampBitmap,
                    rowMenu: RowMenu, key: new ValueKey<Guid>(row.TaskId)));
            }

            list = new Scrollbar(
                controller: ListScroll,
                child: new SingleChildScrollView(
                    controller: ListScroll,
                    child: new Column(
                        spacing: 0,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        mainAxisSize: MainAxisSize.Min,
                        children: children)))
            { AutoHide = false };
        }

        return new Column(
            spacing: 6f,
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            mainAxisSize: MainAxisSize.Max,
            children: new Widget[] { pills, new Expanded(child: list) });
    }

    private Widget BuildUndatedHeader(ColorScheme colors) =>
        new Padding(
            EdgeInsets.Only(top: 8f, bottom: 2f),
            child: new Text(Lang.Get("scribe:calendar-filter-undated"), new TextStyle
            {
                FontSize = Style.FontSize * 0.85f,
                Weight = FontWeight.Bold,
                Color = colors.OnSurfaceVariant,
                FontFamily = ScribeTaskFont.ButtonFamily,
            }));

    private Widget BuildFilterPill(ScribeCalendarFilter filter, ColorScheme colors)
    {
        bool active = ActiveFilter == filter;
        Vector4 chipColor = FilterColor(filter);
        Vector4 bg = active ? chipColor with { W = 1f } : colors.SurfaceHigh with { W = 1f };
        Vector4 fg = active ? ScribeRowConstants.NavActiveGlyph : colors.OnSurfaceVariant;

        string name = Lang.Get("scribe:calendar-filter-" + filter.ToString().ToLowerInvariant());
        int count = FilterCounts.TryGetValue(filter, out int c) ? c : 0;
        string label = filter == ScribeCalendarFilter.All || count == 0
            ? name
            : Lang.Get("scribe:scribe-assignment-filter-count", name, count);

        return new GestureDetector(
            onTap: _ => OnFilterChanged(filter),
            child: new Container(
                style: new BoxStyle
                {
                    Color = bg,
                    CornerRadius = new Vector4(10f),
                    BorderThickness = 1f,
                    BorderColor = colors.Border,
                    Padding = EdgeInsets.Symmetric(horizontal: 8f, vertical: 3f),
                },
                child: new Text(label, new TextStyle { FontSize = 12f, Color = fg, FontFamily = ScribeTaskFont.ButtonFamily })));
    }

    /// <summary>The pill for the selected day: always active, and a tap clears the day.</summary>
    private Widget BuildDayPill(string label, ColorScheme colors) =>
        new GestureDetector(
            onTap: _ => OnClearDay(),
            child: new Container(
                style: new BoxStyle
                {
                    Color = ScribeRowConstants.ReadFilterActive with { W = 1f },
                    CornerRadius = new Vector4(10f),
                    BorderThickness = 1f,
                    BorderColor = colors.Border,
                    Padding = EdgeInsets.Symmetric(horizontal: 8f, vertical: 3f),
                },
                child: new Text(label, new TextStyle
                {
                    FontSize = 12f,
                    Color = ScribeRowConstants.NavActiveGlyph,
                    FontFamily = ScribeTaskFont.ButtonFamily,
                })));

    private static Vector4 FilterColor(ScribeCalendarFilter filter) => filter switch
    {
        ScribeCalendarFilter.Today => ScribeRowConstants.ReadFilterActive,
        ScribeCalendarFilter.Upcoming => ScribeRowConstants.ReadFilterOther,
        ScribeCalendarFilter.Past => ScribeRowConstants.ReadFilterPinned,
        ScribeCalendarFilter.Overdue => ScribeRowConstants.DateChipOverdue,
        ScribeCalendarFilter.Completed => ScribeRowConstants.ReadFilterCompleted,
        ScribeCalendarFilter.Incomplete => ScribeRowConstants.ReadFilterActive,
        ScribeCalendarFilter.Undated => ScribeRowConstants.ReadFilterOther,
        _ => ScribeRowConstants.ReadFilterAll,
    };

    // ---- right: the month ----

    private Widget BuildMonthPane(ColorScheme colors)
    {
        // One row, as in Google Calendar: Today, Year, previous, next, then the month title left-aligned.
        var header = BuildHeaderRow(colors, Style, MonthTitle, (OnPreviousMonth, OnNextMonth),
            (Lang.Get("scribe:calendar-today"), OnToday),
            (Lang.Get("scribe:calendar-year"), OnYear));

        var pane = new List<Widget> { header };

        int columns = ScribeCalendarMonth.ColumnsFor(Month.Days.Count);
        float cellFont = Style.FontSize * 0.78f;
        float lineHeight = cellFont * 1.35f;
        int rowCount = (Month.Days.Count + columns - 1) / columns;
        float minCellHeight = lineHeight * (MinDayBoxLines + 1) + 10f;
        // The boxes grow to fill the pane when the month's rows fit; a month too tall for it scrolls at the minimum.
        float cellHeight = MathF.Max(minCellHeight, (GridHeight - 4f * (rowCount - 1)) / rowCount);
        int boxLines = Math.Max(MinDayBoxLines, (int)((cellHeight - 10f) / lineHeight) - 1);

        var gridRows = new List<Widget>();
        for (int start = 0; start < Month.Days.Count; start += columns)
        {
            var cells = new List<Widget>();
            for (int i = 0; i < columns; i++)
            {
                int index = start + i;
                cells.Add(new Expanded(child: index < Month.Days.Count
                    ? BuildDayBox(Month.Days[index], colors, cellFont, lineHeight, cellHeight, boxLines)
                    : new SizedBox(height: cellHeight)));
            }
            gridRows.Add(new Row(
                spacing: 4f,
                crossAxisAlignment: CrossAxisAlignment.Start,
                mainAxisSize: MainAxisSize.Max,
                children: cells));
        }

        pane.Add(new Expanded(child: new SingleChildScrollView(
            child: new Column(
                spacing: 4f,
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                mainAxisSize: MainAxisSize.Min,
                children: gridRows))));

        return new Column(
            spacing: 6f,
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            mainAxisSize: MainAxisSize.Max,
            children: pane);
    }

    /// <summary>The header row both views share: a button per entry, then the title left-aligned.</summary>
    internal static Widget BuildHeaderRow(ColorScheme colors, ScribeRowStyle style, string title,
        (Action Previous, Action Next) arrows, params (string Label, Action OnTap)[] buttons)
    {
        var navStyle = new TextStyle { FontSize = 14f, Color = colors.OnPrimary, FontFamily = ScribeTaskFont.ButtonFamily };
        var children = new List<Widget>();
        foreach (var (label, onTap) in buttons)
        {
            children.Add(new Button(child: new Text(label, navStyle), onTap: _ => onTap()));
        }
        children.Add(new Row(
            spacing: 0f,
            crossAxisAlignment: CrossAxisAlignment.Center,
            mainAxisSize: MainAxisSize.Min,
            children: new Widget[]
            {
                new ScribeCalendarArrow("<", navStyle.FontSize, arrows.Previous),
                new ScribeCalendarArrow(">", navStyle.FontSize, arrows.Next),
            }));
        children.Add(new Expanded(child: new Padding(EdgeInsets.Only(left: 4f), child: new Text(title, new TextStyle
        {
            FontSize = style.FontSize * 1.05f,
            Weight = FontWeight.Bold,
            Color = colors.OnSurface,
            FontFamily = ScribeTaskFont.ButtonFamily,
            SoftWrap = true,
            Align = TextAlignment.Left,
        }))));
        return new Row(
            spacing: 6f,
            crossAxisAlignment: CrossAxisAlignment.Center,
            mainAxisSize: MainAxisSize.Max,
            children: children);
    }

    private Widget BuildDayBox(ScribeCalendarDay day, ColorScheme colors, float fontSize, float lineHeight, float cellHeight, int boxLines)
    {
        var (shown, hidden) = ScribeCalendarMonth.Fit(day.BlockIndices.Count, boxLines);

        var lines = new List<Widget>
        {
            new Row(mainAxisSize: MainAxisSize.Max, children: new Widget[]
            {
                // The whole bar to the right of the number filters to the day, not just the digits.
                new Expanded(child: new ScribeHoverBuilder(
                    onTap: () => OnDayFilter(day.Day),
                    builder: hovered => new Container(
                        style: new BoxStyle(),
                        child: new Text(day.Day.ToString(), new TextStyle
                        {
                            FontSize = fontSize,
                            Weight = FontWeight.Bold,
                            Color = ScribeCalendarHover.Text(colors, day.IsToday ? colors.OnSurface : colors.OnSurfaceVariant, hovered),
                            FontFamily = ScribeTaskFont.ButtonFamily,
                        })))),
            }),
        };
        for (int i = 0; i < shown; i++)
        {
            var row = Rows[day.BlockIndices[i]];
            lines.Add(new ScribeCalendarDayTask(row, fontSize, lineHeight, colors.OnSurface, RowMenu,
                () => OnDayFilter(day.Day), key: new ValueKey<Guid>(row.TaskId)));
        }
        if (hidden > 0)
        {
            lines.Add(new Text(Lang.Get("scribe:calendar-day-more", hidden), new TextStyle
            {
                FontSize = fontSize,
                Color = colors.OnSurfaceVariant,
                FontFamily = ScribeTaskFont.ButtonFamily,
            }));
        }

        bool selected = SelectedDay == day.Day;
        return new SizedBox(
            height: cellHeight,
            child: new ScribeHoverBuilder(
                onTap: () => OnDayCreate(day.Day),
                builder: hovered => new Container(
                style: new BoxStyle
                {
                    Color = ScribeCalendarHover.Fill(colors, colors.SurfaceHigh with { W = 1f }, hovered),
                    CornerRadius = new Vector4(4f),
                    BorderThickness = selected || day.IsToday ? 2f : 1f,
                    BorderColor = selected ? colors.OnSurface : day.IsToday ? colors.Primary : colors.Border,
                    Padding = EdgeInsets.Symmetric(horizontal: 4f, vertical: 2f),
                },
                child: new Column(
                    spacing: 0,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    mainAxisSize: MainAxisSize.Max,
                    children: lines))));
    }
}

/// <summary>
/// One task line inside a month day box: the task's text on a single ellipsised line, dimmed with a thin line
/// through it once checked. Right-click opens the row menu; a left click runs <see cref="OnTap"/>.
/// </summary>
internal sealed class ScribeCalendarDayTask : StatefulWidget
{
    public ScribeCalendarDayTask(ScribeReadRowData data, float fontSize, float lineHeight, Vector4 textColor,
        ScribeRowMenuHost rowMenu, Action onTap, Gui.Widgets.Framework.Key? key = null)
        : base(key)
    {
        OnTap = onTap;
        Data = data;
        FontSize = fontSize;
        LineHeight = lineHeight;
        TextColor = textColor;
        RowMenu = rowMenu;
    }

    public ScribeReadRowData Data { get; }
    public float FontSize { get; }
    public float LineHeight { get; }
    public Vector4 TextColor { get; }
    public ScribeRowMenuHost RowMenu { get; }
    public Action OnTap { get; }

    public override State CreateState() => new ScribeCalendarDayTaskState();
}

internal sealed class ScribeCalendarDayTaskState : State<ScribeCalendarDayTask>
{
    private readonly ScribeRowMenuAnchor menu = new();
    private bool hovered;

    public override void InitState()
    {
        base.InitState();
        menu.Mount(Widget.RowMenu, Widget.Data.TaskId, () => Element?.RenderObject, rowSurface: "calendar-day");
    }

    public override void Dispose()
    {
        menu.Unmount();
        base.Dispose();
    }

    public override void UpdateWidget(ScribeCalendarDayTask oldWidget)
    {
        base.UpdateWidget(oldWidget);
        menu.Update(Widget.RowMenu, Widget.Data.TaskId);
    }

    public override Widget Build(BuildContext context)
    {
        var data = Widget.Data;
        // A fully transparent W would read as the "unset" sentinel, so dimming keeps some alpha.
        var colors = Theme.Of(context).ColorScheme;
        Vector4 color = ScribeCalendarHover.Text(colors, data.Done ? Widget.TextColor with { W = 0.55f } : Widget.TextColor, hovered);
        Widget line = new RichText(
            new TextSpan(data.IsCraft
                ? data.Label
                : ScribeDisplayText.Compose(data.Kind, data.Text, data.DisplayName, data.CurrentQuantity, data.TargetQuantity)),
            new TextStyle { FontSize = Widget.FontSize, Color = color, FontFamily = ScribeTaskFont.ButtonFamily },
            maxLines: 1,
            overflow: TextOverflow.Ellipsis);

        if (data.Done)
        {
            float thickness = MathF.Max(1f, Widget.LineHeight * 0.07f);
            // The row and its loose Flexible let the stack shrink to the text, so the line spans the text only.
            line = new Row(
                mainAxisSize: MainAxisSize.Min,
                children: new Widget[]
                {
                    new Flexible(child: new Stack(children: new Widget[]
                    {
                        line,
                        new Positioned(left: 0f, right: 0f, top: Widget.LineHeight / 2f - thickness / 2f, height: thickness,
                            child: new Container(style: new BoxStyle { Color = color })),
                    })),
                });
        }

        return menu.Wrap(new MouseRegion(
            onEnter: _ => { if (!hovered) SetState(() => hovered = true); },
            onExit: _ => { if (hovered) SetState(() => hovered = false); },
            child: new GestureDetector(
                onTap: _ => Widget.OnTap(),
                onPress: e => menu.Secondary(e, context),
                child: new SizedBox(height: Widget.LineHeight, child: line))));
    }
}

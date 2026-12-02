using System;
using System.Collections.Generic;
using Gui.Core.Layout;           // MainAxisSize
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, FontWeight
using Gui.Widgets.Basic;         // Text, Container
using Gui.Widgets.Framework;     // Widget, StatelessWidget, BuildContext, ColorScheme
using Gui.Widgets.Input;         // GestureDetector
using Gui.Widgets.Layout;        // Column, Row, Expanded, Padding, SizedBox, Center
using Gui.Widgets.Painting;      // BoxStyle
using OpenTK.Mathematics;        // Vector4
using Scribe.Core;
using Vintagestory.API.Common;   // EnumMonth
using Vintagestory.API.Config;   // Lang

namespace Scribe;

/// <summary>
/// The Calendar's year view: twelve small month grids in four columns by three rows, each cell a day number.
/// A day holding a dated task has a small filled corner tab; today and the selected day keep the month view's
/// borders. A left-click on a day or a month's name asks the dialog to open the month view. It shows no task
/// text and offers no create popup, and it does not scroll: the cells are sized from the pane's estimated
/// size, and a cell too small for a legible number drops the number and stays clickable.
/// </summary>
internal sealed class ScribeCalendarYearContent : StatelessWidget
{
    /// <summary>The smallest day-number font drawn; a smaller one is omitted.</summary>
    public const float MinNumberFont = 7f;

    private const float MonthGap = 6f;
    private const float CellGap = 2f;

    /// <summary>The corner tab's leg as a share of the smaller cell side.</summary>
    private const float TabShare = 0.4f;

    public ScribeCalendarYearContent(
        IReadOnlyList<ScribeCalendarMonthGrid> months,
        int year,
        string title,
        (int Year, int Month, int Day)? selectedDay,
        ScribeRowStyle style,
        float paneWidth,
        float paneHeight,
        Action onToday,
        Action onMonthView,
        Action onPreviousYear,
        Action onNextYear,
        Action<int, int> onPickDay,
        Action<int> onPickMonth)
    {
        Months = months;
        Year = year;
        Title = title;
        SelectedDay = selectedDay;
        Style = style;
        PaneWidth = paneWidth;
        PaneHeight = paneHeight;
        OnToday = onToday;
        OnMonthView = onMonthView;
        OnPreviousYear = onPreviousYear;
        OnNextYear = onNextYear;
        OnPickDay = onPickDay;
        OnPickMonth = onPickMonth;
    }

    public IReadOnlyList<ScribeCalendarMonthGrid> Months { get; }
    public int Year { get; }
    public string Title { get; }
    public (int Year, int Month, int Day)? SelectedDay { get; }
    public ScribeRowStyle Style { get; }

    /// <summary>The estimated size the twelve grids have to fit, below the header row.</summary>
    public float PaneWidth { get; }
    public float PaneHeight { get; }

    public Action OnToday { get; }
    public Action OnMonthView { get; }
    public Action OnPreviousYear { get; }
    public Action OnNextYear { get; }

    /// <summary>Called with a month and a day of the shown year when a day cell is tapped.</summary>
    public Action<int, int> OnPickDay { get; }

    /// <summary>Called with a month of the shown year when its name is tapped.</summary>
    public Action<int> OnPickMonth { get; }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;

        var header = ScribeCalendarContent.BuildHeaderRow(colors, Style, Title, (OnPreviousYear, OnNextYear),
            (Lang.Get("scribe:calendar-today"), OnToday),
            (Lang.Get("scribe:calendar-month"), OnMonthView));

        int dayCount = Months.Count > 0 ? Months[0].Days.Count : 1;
        int columns = ScribeCalendarMonth.ColumnsFor(dayCount);
        int rowCount = (dayCount + columns - 1) / columns;

        float nameFont = Style.FontSize * 0.85f;
        float nameHeight = nameFont * 1.35f + 4f;
        float monthWidth = (PaneWidth - 3 * MonthGap) / 4f;
        float monthHeight = (PaneHeight - 2 * MonthGap) / 3f;
        float cellWidth = (monthWidth - 8f - (columns - 1) * CellGap) / columns;
        float cellHeight = MathF.Max(1f, (monthHeight - nameHeight - 8f - (rowCount - 1) * CellGap) / rowCount);
        float numberFont = MathF.Min(Style.FontSize * 0.78f, MathF.Min(cellWidth, cellHeight) * 0.6f);
        bool showNumbers = numberFont >= MinNumberFont;

        var monthRows = new List<Widget>();
        for (int row = 0; row < 3; row++)
        {
            var cells = new List<Widget>();
            for (int col = 0; col < 4; col++)
            {
                var month = Months[row * 4 + col];
                cells.Add(new Expanded(child: BuildMonth(month, colors, nameFont, nameHeight, columns, cellWidth, cellHeight, numberFont, showNumbers)));
            }
            monthRows.Add(new Expanded(child: new Row(
                spacing: MonthGap,
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                mainAxisSize: MainAxisSize.Max,
                children: cells)));
        }

        return new Column(
            spacing: 6f,
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            mainAxisSize: MainAxisSize.Max,
            children: new Widget[]
            {
                header,
                new Expanded(child: new Column(
                    spacing: MonthGap,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    mainAxisSize: MainAxisSize.Max,
                    children: monthRows)),
            });
    }

    private Widget BuildMonth(ScribeCalendarMonthGrid month, ColorScheme colors, float nameFont, float nameHeight,
        int columns, float cellWidth, float cellHeight, float numberFont, bool showNumbers)
    {
        var name = new GestureDetector(
            onTap: _ => OnPickMonth(month.Month),
            child: new SizedBox(
                height: nameHeight,
                child: new Text(Lang.Get("month-" + (EnumMonth)month.Month), new TextStyle
                {
                    FontSize = nameFont,
                    Weight = FontWeight.Bold,
                    Color = colors.OnSurface,
                    FontFamily = ScribeTaskFont.ButtonFamily,
                })));

        var gridRows = new List<Widget>();
        for (int start = 0; start < month.Days.Count; start += columns)
        {
            var cells = new List<Widget>();
            for (int i = 0; i < columns; i++)
            {
                int index = start + i;
                cells.Add(new Expanded(child: index < month.Days.Count
                    ? BuildCell(month.Month, month.Days[index], colors, cellWidth, cellHeight, numberFont, showNumbers)
                    : new SizedBox(height: cellHeight)));
            }
            gridRows.Add(new Row(
                spacing: CellGap,
                crossAxisAlignment: CrossAxisAlignment.Start,
                mainAxisSize: MainAxisSize.Max,
                children: cells));
        }

        return new Container(
            style: new BoxStyle
            {
                Color = colors.Surface with { W = 1f },
                CornerRadius = new Vector4(4f),
                BorderThickness = 1f,
                BorderColor = colors.Border,
                Padding = EdgeInsets.Symmetric(horizontal: 4f, vertical: 2f),
            },
            child: new Column(
                spacing: CellGap,
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                mainAxisSize: MainAxisSize.Max,
                children: new Widget[] { name, new Column(
                    spacing: CellGap,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    mainAxisSize: MainAxisSize.Min,
                    children: gridRows) }));
    }

    private Widget BuildCell(int month, ScribeCalendarYearDay day, ColorScheme colors, float cellWidth, float cellHeight,
        float numberFont, bool showNumbers)
    {
        bool selected = SelectedDay == (Year, month, day.Day);
        Vector4 baseFill = colors.SurfaceHigh with { W = 1f };
        float tabSize = MathF.Max(3f, MathF.Min(cellWidth, cellHeight) * TabShare);

        return new ScribeHoverBuilder(onTap: () => OnPickDay(month, day.Day), builder: hovered => new SizedBox(
            height: cellHeight,
            child: new Stack(children: new Widget[]
            {
            new Positioned(left: 0f, top: 0f, right: 0f, bottom: 0f, child: new Container(
                style: new BoxStyle
                {
                    Color = ScribeCalendarHover.Fill(colors, baseFill, hovered),
                    CornerRadius = new Vector4(2f),
                    BorderThickness = selected || day.IsToday ? 2f : 1f,
                    BorderColor = selected ? colors.OnSurface : day.IsToday ? colors.Primary : colors.Border,
                },
                child: showNumbers
                    ? new Center(child: new Text(day.Day.ToString(), new TextStyle
                    {
                        FontSize = numberFont,
                        Weight = day.IsToday ? FontWeight.Bold : FontWeight.Normal,
                        Color = ScribeCalendarHover.Text(colors,
                            day.HasTask || day.IsToday ? colors.OnSurface : colors.OnSurfaceVariant, hovered),
                        FontFamily = ScribeTaskFont.ButtonFamily,
                    }))
                    : null)),
            // The corner tab marks a day holding a task.
            new Positioned(right: 1f, top: 1f, width: day.HasTask ? tabSize : 0f, height: day.HasTask ? tabSize : 0f,
                child: day.HasTask ? new ScribeCornerTab(tabSize, colors.Primary) : new SizedBox(width: 0f, height: 0f)),
            })));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Gui.Widgets.Framework;     // Widget
using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;   // EnumMonth
using Vintagestory.API.Config;   // Lang
using Vintagestory.API.MathTools;

namespace Scribe;

/// <summary>
/// The Calendar block's dialog: the Lectern's look (the shared theme and page art) whose Read view is the
/// Calendar view, a filterable task list beside a month view (<see cref="ScribeCalendarContent"/>). The viewed
/// month and the filter live for as long as the dialog is open, across tab switches. The Edit, Pinned and Guest
/// Book tabs are the inherited ones.
/// </summary>
public sealed class GuiDialogScribeCalendar : ScribeDialogBase
{
    private ScribeCalendarFilter filter = ScribeCalendarFilter.All;

    /// <summary>Month or year view, the viewed month and year, and the day the list is filtered to (while a day
    /// is selected, no filter pill is active). Lives for as long as the dialog is open, across tab switches.</summary>
    private ScribeCalendarView view = ScribeCalendarView.Initial;

    /// <summary>The day the create popup is open for, if any.</summary>
    private (int Year, int Month, int Day)? createDay;

    /// <summary>The day a Tracker, Link or Craft chosen in the create popup's caret will be added to from the
    /// Handbook; null when no add waits. The create popup stays open while it is set.</summary>
    private (int Year, int Month, int Day)? armedDay;

    /// <summary>The in-game day the view was last built for, so a day change rebuilds it.</summary>
    private ScribeDate? lastDay;

    public GuiDialogScribeCalendar(BlockPos pos, IScribeDocumentHost host, ICoreClientAPI capi)
        : base(pos, host, capi)
    {
    }

    /// <summary>Editor access needs a server lock round-trip; the grant lands asynchronously (same as the Lectern).</summary>
    protected override bool EditorAccessIsAsync => true;

    /// <summary>Guest Book, then Inbox once the player has received an assignment, after Read/Edit/Pinned.</summary>
    protected override IEnumerable<Widget> GetExtraNavButtons()
    {
        var colors = ScribeTheme.For(modSystem.MySettings.PixelArtDisplay).ColorScheme;
        yield return TitleButton(
            "scribeguest",
            "scribe-tab-guestbook",
            colors.OnSurfaceVariant,
            NavButtonSize,
            OnClickSwitchToVisitors,
            boxShadows: NavButtonShadow,
            activeColor: IsVisitorsView ? ScribeRowConstants.NavActiveGuestbook : null);
        if (modSystem.MyReceivedAssignments.Count > 0)
        {
            yield return TitleButton(
                "scribeinboxarrow",
                "scribe-tab-inbox",
                colors.OnSurfaceVariant,
                NavButtonSize,
                OnClickSwitchToInbox,
                boxShadows: NavButtonShadow,
                activeColor: IsInboxView ? ScribeRowConstants.NavActiveGuestbook : null,
                shimmer: ShowInboxShimmer);
        }
    }

    private protected override string ReadNavIconName => "scribecalendar";

    private protected override string ReadNavTooltipKey => "calendar-view-label";

    protected override Widget BuildCentralRegion() =>
        IsReadView ? BuildCalendarContent() : base.BuildCentralRegion();

    private Widget BuildCalendarContent()
    {
        var today = ScribeWorldCalendar.Today(capi.World);
        var shape = ScribeWorldCalendar.Shape(capi.World);
        lastDay = today;

        var rows = BuildReadRowData();
        var blocks = rows.Select(r => host.Document.Blocks[r.Index]).ToList();

        var counts = ScribeCalendarFilterRules.All.ToDictionary(
            f => f, f => ScribeCalendarFilterRules.Count(blocks, f, today, shape));
        var (year, month) = view.ViewedMonth ?? (today.Year, today.Month);
        var selectedDay = view.SelectedDay;
        IReadOnlyList<int> order;
        if (selectedDay is { } picked)
        {
            var pickedMonth = ScribeCalendarMonth.Build(picked.Year, picked.Month, blocks, today, shape);
            order = pickedMonth.Days[Math.Min(picked.Day, pickedMonth.Days.Count) - 1].BlockIndices;
        }
        else order = ScribeCalendarFilterRules.Ordered(blocks, filter, today, shape);
        var monthModel = ScribeCalendarMonth.Build(year, month, blocks, today, shape);
        string title = Lang.Get("scribe:calendar-month-title",
            Lang.Get("month-" + (EnumMonth)monthModel.Month), monthModel.Year);
        Widget? yearPane = view.IsYearView ? BuildYearPane(blocks, today, shape) : null;

        return new ScribeCalendarContent(
            rows: rows,
            listOrder: order,
            filterCounts: counts,
            activeFilter: selectedDay is null ? filter : null,
            onFilterChanged: OnFilterChanged,
            month: monthModel,
            monthTitle: title,
            onPreviousMonth: () => MoveMonth(monthModel, previous: true),
            onNextMonth: () => MoveMonth(monthModel, previous: false),
            onToday: OnToday,
            onToggleTask: OnReadViewCompleteTask,
            onTogglePinned: OnReadViewTogglePinned,
            onOpenLink: OpenRowLink,
            style: RowStyle,
            listScroll: sharedScrollController,
            currentShade: CurrentShade,
            assignedStampBitmap: modSystem.GetGuiTextureBitmap(ScribeAssignedTaskIcon.Asset),
            externalStampBitmap: modSystem.GetGuiTextureBitmap(ScribeExternalInfoIcon.Asset),
            readOnly: ReadViewIsReadOnly,
            showSubtitleRow: modSystem.VisualTuning.ShowSubtitleRow,
            rowMenu: RowMenu,
            gridHeight: EstimateMonthGridHeight(),
            selectedDay: selectedDay is { } sel && sel.Year == year && sel.Month == month ? sel.Day : null,
            onDayFilter: day => OnDayFilter(year, month, day),
            onDayCreate: day => OnDayCreate(year, month, day),
            createTitle: !view.IsYearView && createDay is { } c
                ? Lang.Get("scribe:calendar-create-title",
                    ScribeWorldCalendar.Format(capi.World, ScribeDate.Create(c.Year, c.Month, c.Day), DateOrder))
                : null,
            onCreateSubmit: OnCreateSubmit,
            onCreateCancel: OnCreateCancel,
            onCreateArm: OnCreateArm,
            createArmed: armedDay is not null,
            onYear: OnEnterYear,
            yearPane: yearPane,
            dayPillLabel: selectedDay is { } d
                ? ScribeWorldCalendar.Format(capi.World, ScribeDate.Create(d.Year, d.Month, d.Day), DateOrder)
                : null,
            onClearDay: () => ChangeView(view.ClearSelectedDay()));
    }

    private Widget BuildYearPane(IReadOnlyList<ScribeBlock> blocks, ScribeDate today, IScribeCalendarShape shape)
    {
        int year = view.YearShown(today);
        return new ScribeCalendarYearContent(
            months: ScribeCalendarYear.Build(year, blocks, today, shape),
            year: year,
            title: Lang.Get("scribe:calendar-year-title", year),
            selectedDay: view.SelectedDay,
            style: RowStyle,
            paneWidth: EstimateRightPaneWidth(),
            paneHeight: EstimateMonthGridHeight(),
            onToday: () => ChangeView(view.ShowToday()),
            onMonthView: () => ChangeView(view.ReturnToMonth()),
            onPreviousYear: () => ChangeView(view.PreviousYear(today)),
            onNextYear: () => ChangeView(view.NextYear(today)),
            onPickDay: (month, day) => ChangeView(view.PickDay(year, month, day)),
            onPickMonth: month => ChangeView(view.PickMonth(year, month)));
    }

    /// <summary>The right-hand pane's share of the central region's width: the region less its padding and the gap
    /// between the panes, split 5 to 6 with the list.</summary>
    private float EstimateRightPaneWidth()
    {
        float inner = host.GetLayout(modSystem.MySettings.PixelArtSize).InnerW;
        return MathF.Max(0f, (inner - 28f) * 6f / 11f);
    }

    private void ChangeView(ScribeCalendarView next)
    {
        view = next;
        if (IsOpened()) ForceRebuild();
    }

    /// <summary>Opens the year view; a create popup or a day armed for a Handbook add is dropped with the month view.</summary>
    private void OnEnterYear()
    {
        createDay = null;
        armedDay = null;
        ChangeView(view.EnterYear(ScribeWorldCalendar.Today(capi.World)));
    }

    /// <summary>The month grid's share of the central region: the region's height less the tab header, padding,
    /// month title row and the Today button row.</summary>
    private float EstimateMonthGridHeight()
    {
        float inner = host.GetLayout(modSystem.MySettings.PixelArtSize).InnerH;
        float font = RowStyle.FontSize;
        return MathF.Max(0f, inner - font * 8f);
    }

    private void OnFilterChanged(ScribeCalendarFilter picked)
    {
        if (filter == picked && view.SelectedDay is null) return;
        filter = picked;
        ChangeView(view.ClearSelectedDay());
    }

    /// <summary>Filters the list to one day; tapping the selected day again clears it.</summary>
    private void OnDayFilter(int year, int month, int day)
    {
        ChangeView(view.SelectedDay == (year, month, day) ? view.ClearSelectedDay() : view.WithSelectedDay(year, month, day));
    }

    /// <summary>Opens the create popup for a day. Refused (with the usual message) while another player holds the
    /// editor or the document is read-only.</summary>
    private void OnDayCreate(int year, int month, int day)
    {
        if (ReadViewIsReadOnly || RefuseWhileLockedByOther()) return;
        createDay = (year, month, day);
        if (IsOpened()) ForceRebuild();
    }

    private void OnCreateCancel()
    {
        createDay = null;
        armedDay = null;
        if (IsOpened()) RebuildBody();
    }

    /// <summary>Remembers the popup's day and opens the Handbook for the player to pick the item; the popup stays
    /// open until the pick, Cancel or a close.</summary>
    private void OnCreateArm(ScribeAddKind kind)
    {
        if (createDay is not { } day) return;
        if (RefuseWhileLockedByOther()) return;
        armedDay = day;
        DispatchItemKindGuide();
        if (IsOpened()) RebuildBody();
    }

    /// <summary>With a remembered day, sends a Handbook add straight to the Calendar's document dated that day: an
    /// optimistic copy, then one message. No editor lock is taken and the tab does not change. The day is
    /// forgotten and the popup closes whatever the outcome.</summary>
    private protected override bool TryDivertHandbookAdd(Action<ScribeDocument> build)
    {
        if (armedDay is not { } day) return false;
        if (!IsReadView || view.IsYearView)
        {
            armedDay = null;
            return false;
        }

        armedDay = null;
        createDay = null;
        var picked = new ScribeDocument();
        build(picked);
        if (picked.Blocks.Count > 0 && !ReadViewIsReadOnly && !RefuseWhileLockedByOther())
        {
            var date = ScribeDate.Create(day.Year, day.Month, day.Day);
            var insert = ScribePlayerSettings.NormalizeNewTaskInsert(modSystem.MySettings.NewTaskInsert);

            var bytes = ScribeDocumentCodec.Serialize(host.Document);
            if (ScribeDocumentCodec.TryDeserialize(bytes, out var copy) && copy is not null
                && copy.TryAddDatedBlocks(picked.Blocks, date, copy.InsertIndex(insert)))
            {
                host.ApplyLocalOptimisticEdit(copy);
            }
            capi.Network.GetChannel(ScribeModSystem.NetworkChannelName).SendPacket(new ScribeAddDatedBlocksMessage
            {
                DocId = host.Document.DocId.ToByteArray(),
                Blocks = ScribeDocumentCodec.Serialize(picked),
                Year = day.Year,
                Month = day.Month,
                Day = day.Day,
                Insert = (int)insert,
            });
        }

        if (IsOpened()) ForceRebuild();
        return true;
    }

    /// <summary>Forgets a remembered day with the dialog.</summary>
    public override void OnGuiClosed()
    {
        armedDay = null;
        createDay = null;
        base.OnGuiClosed();
    }

    /// <summary>Adds the task to an optimistic copy of the document, sends it, and filters the list to its day.</summary>
    private void OnCreateSubmit(string text)
    {
        if (createDay is not { } day) return;
        if (RefuseWhileLockedByOther()) return;
        var date = ScribeDate.Create(day.Year, day.Month, day.Day);
        var insert = ScribePlayerSettings.NormalizeNewTaskInsert(modSystem.MySettings.NewTaskInsert);

        var bytes = ScribeDocumentCodec.Serialize(host.Document);
        if (ScribeDocumentCodec.TryDeserialize(bytes, out var copy) && copy is not null
            && copy.TryAddDatedTask(text, date, copy.InsertIndex(insert)))
        {
            host.ApplyLocalOptimisticEdit(copy);
        }
        capi.Network.GetChannel(ScribeModSystem.NetworkChannelName).SendPacket(new ScribeAddDatedTaskMessage
        {
            DocId = host.Document.DocId.ToByteArray(),
            Text = text,
            Year = day.Year,
            Month = day.Month,
            Day = day.Day,
            Insert = (int)insert,
        });

        createDay = null;
        if (IsOpened()) ForceRebuild();
    }

    private void MoveMonth(ScribeCalendarMonth shown, bool previous)
    {
        var (year, month) = previous
            ? ScribeCalendarMonth.Previous(shown.Year, shown.Month)
            : ScribeCalendarMonth.Next(shown.Year, shown.Month);
        ChangeView(view with { ViewedMonth = (year, month) });
    }

    private void OnToday()
    {
        ChangeView(view.ShowToday());
    }

    /// <summary>A dialog left open across an in-game day change rebuilds the Calendar view so the today border
    /// and the chip statuses stay true.</summary>
    public override void OnRenderGUI(float deltaTime)
    {
        base.OnRenderGUI(deltaTime);
        if (!IsOpened() || !IsReadView || lastDay is not { } last) return;
        var today = ScribeWorldCalendar.Today(capi.World);
        if (ScribeDateRules.ShouldRebuildForDayChange(last, today, anyDatedDisplayed: true))
        {
            lastDay = today;
            RebuildBody();
        }
    }
}

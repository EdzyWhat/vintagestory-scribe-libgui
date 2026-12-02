using System.Collections.Generic;
using System.Linq;
using Gui.Rendering;             // EdgeInsets
using Gui.Rendering.Text;        // TextStyle, TextAlignment, FontWeight
using Gui.Widgets.Basic;         // Text, Button, ButtonVariant
using Gui.Widgets.Framework;     // Widget, StatefulWidget, State, StatelessWidget, BuildContext, Theme, ColorScheme, ValueKey, Key
using Gui.Widgets.Input;         // GestureDetector, MouseRegion
using Gui.Widgets.Layout;        // Row, Padding, Expanded, CrossAxisAlignment, MainAxisSize, Column, Center
using Gui.Widgets.Scroll;        // Scrollbar, SingleChildScrollView
using Gui.Widgets.Gestures;      // ScrollController
using Gui.Core.Layout;           // MainAxisSize
using OpenTK.Mathematics;        // Vector4
using Scribe.Core;                // ScribeLinkTarget
using Vintagestory.API.Config;   // Lang

namespace Scribe;

/// <summary>
/// One selectable row of a staged document on the Create Assignments tab. Reuses <see cref="ScribeReadRowData"/>
/// and <see cref="ScribeReadRow.BuildItemContent"/>'s per-kind rendering shape, but not <see cref="ScribeReadRow"/>
/// itself: this is a picker, so it drops the pin affordance, "switch to editor" footer, cuneiform display, and
/// Done checkbox in favor of an independent Selected checkbox. Selection lives on the dialog
/// (<see cref="GuiDialogScribeAssignmentDesk"/>) because the parent-cascades-to-subtasks rule touches several rows at once.
/// A row of the Desk's own document opens the dialog's row menu on a right-click; a staged item's row has no menu.
/// </summary>
internal sealed class ScribeAssignmentStageRow : StatefulWidget
{
    public ScribeAssignmentStageRow(ScribeReadRowData data, bool selected, System.Action<System.Guid> onToggleSelected,
        ScribeRowStyle style, ScribeRowMenuHost? rowMenu = null, Gui.Widgets.Framework.Key? key = null) : base(key)
    {
        RowMenu = rowMenu;
        Data = data;
        Selected = selected;
        OnToggleSelected = onToggleSelected;
        Style = style;
    }

    public ScribeReadRowData Data { get; }
    public bool Selected { get; }
    public System.Action<System.Guid> OnToggleSelected { get; }
    public ScribeRowStyle Style { get; }
    public ScribeRowMenuHost? RowMenu { get; }

    public override State CreateState() => new ScribeAssignmentStageRowState();
}

internal sealed class ScribeAssignmentStageRowState : State<ScribeAssignmentStageRow>
{
    private readonly ScribeRowMenuAnchor menu = new();

    public override void InitState()
    {
        base.InitState();
        menu.Mount(Widget.RowMenu, Widget.Data.TaskId, () => Element?.RenderObject);
    }

    public override void Dispose()
    {
        menu.Unmount();
        base.Dispose();
    }

    public override void UpdateWidget(ScribeAssignmentStageRow oldWidget)
    {
        base.UpdateWidget(oldWidget);
        menu.Update(Widget.RowMenu, Widget.Data.TaskId);
    }

    /// <summary>Mirrors <see cref="ScribeReadRow.BuildItemContent"/>'s Tracker/Link/Craft rendering, minus the
    /// open-link gesture and quest-progress line.</summary>
    private Widget BuildItemContent(ColorScheme colors, ScribeRowStyle style)
    {
        float iconSize = ScribeRowConstants.ItemIconSize * (style.ControlSize / ScribeRowConstants.RowCheckboxSize);
        float lineHeight = ScribeRowControlNudge.TextLineHeight(style.FontSize);
        // The leading checkbox is a selection control, so the quest-marker icon can't use that slot; a Quest
        // Link shows it inline instead of the generic book glyph.
        bool isQuestLink = ScribeLinkTarget.IsQuest(Widget.Data.LinkTarget);
        float bandHeight = ScribeLinkIcon.VisualSize(iconSize, Widget.Data.LinkTarget);
        Vector4 linkColor = isQuestLink
            ? style.QuestLinkColor ?? ScribeTheme.QuestLinkAccent
            : style.LinkColor ?? colors.Primary;
        Widget icon = isQuestLink
            ? new ScribeVsIconGlyph("scribequest", ScribeLinkIcon.VisualSize(iconSize, Widget.Data.LinkTarget), linkColor)
            : ScribeLinkIcon.Build(Widget.Data.DisplayStack, Widget.Data.LinkTarget, iconSize, linkColor, lineHeight, heightNeutral: false);
        Widget nameLabel = new Expanded(child: ScribeCenterIfShort.Name(
            ScribeItemLabel.Build(Widget.Data.Label, linkColor, style), style, bandHeight));

        var rowChildren = new List<Widget>();
        if (Widget.Data.IsLink)
        {
            rowChildren.Add(icon);
            rowChildren.Add(nameLabel);
        }
        else // Tracker or Craft parent: have/need counter, then item icon + name.
        {
            bool satisfied = Widget.Data.CurrentQuantity >= Widget.Data.TargetQuantity;
            rowChildren.Add(ScribeCenterIfShort.InBand(
                ScribeTrackerCounterText.Build(Widget.Data.CurrentQuantity, Widget.Data.TargetQuantity, satisfied,
                    strongColor: linkColor, mutedColor: colors.OnSurfaceVariant, lineHeight: lineHeight, cuneiform: style),
                bandHeight));
            rowChildren.Add(icon);
            rowChildren.Add(nameLabel);
        }

        return new Padding(
            EdgeInsets.Only(left: 4f, right: style.FieldPadX),
            child: new Row(
                spacing: style.CheckboxTextGap,
                crossAxisAlignment: CrossAxisAlignment.Start,
                mainAxisSize: MainAxisSize.Max,
                children: rowChildren));
    }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;
        var style = Widget.Style;

        var children = new List<Widget>
        {
            new Padding(
                EdgeInsets.Only(top: ScribeRowControlNudge.CheckboxAndGripTop(style, Widget.Data.IsItemKind)),
                child: ScribeRowControlNudge.BuildTaskCheckbox(
                    context, style, Widget.Selected, _ => Widget.OnToggleSelected(Widget.Data.TaskId),
                    onSecondaryToggle: () => menu.SecondaryToggle(context))),
        };

        Widget textChild = Widget.Data.IsItemKind
            ? BuildItemContent(colors, style)
            : ScribeTaskTextDisplay.Build(Widget.Data.Text, style, colors.OnSurface);
        // A plain Task's due date shows read-only under the text, as it will arrive.
        if (Widget.Data.Chip is not null)
        {
            textChild = new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                mainAxisSize: MainAxisSize.Min,
                children: new Widget[] { textChild, ScribeDateChipView.Build(Widget.Data.Chip, style) });
        }
        children.Add(new Expanded(child: textChild));

        float subtaskIndent = Widget.Data.Depth > 0 ? style.SubtaskIndent : 0f;
        Widget row = new Padding(
            EdgeInsets.Only(
                left: style.RowHorizontalPadding + subtaskIndent,
                right: style.RowHorizontalPadding,
                top: style.RowVerticalPadding,
                bottom: style.RowVerticalPadding),
            child: new Row(
                spacing: style.CheckboxTextGap,
                crossAxisAlignment: CrossAxisAlignment.Start,
                mainAxisSize: MainAxisSize.Max,
                children: children));

        // A right-press anywhere on the row opens the menu; a row without a menu host ignores it.
        if (Widget.RowMenu is not null)
            row = new GestureDetector(onPress: e => menu.Secondary(e, context), child: row);
        return menu.Wrap(new MouseRegion(onHover: menu.NotePointer, child: row));
    }
}

/// <summary>
/// The Create Assignments tab's staged-document content: a plain scrollable list of
/// <see cref="ScribeAssignmentStageRow"/>s, or the empty state when nothing is staged. A picker surface with
/// no animation registry or ghost rows, unlike <see cref="ScribeReadContent"/>.
/// </summary>
internal sealed class ScribeAssignmentStageContent : StatelessWidget
{
    public ScribeAssignmentStageContent(IReadOnlyList<ScribeReadRowData> rows, ISet<System.Guid> selectedTaskIds,
        System.Action<System.Guid> onToggleSelected, bool canPullFromDesk, System.Action onCreateTasks,
        System.Action onPullFromDesk,
        ScribeRowStyle style, ScrollController scrollController, ScribeRowMenuHost? rowMenu = null,
        Gui.Widgets.Framework.Key? key = null) : base(key)
    {
        RowMenu = rowMenu;
        Rows = rows;
        SelectedTaskIds = selectedTaskIds;
        OnToggleSelected = onToggleSelected;
        CanPullFromDesk = canPullFromDesk;
        OnCreateTasks = onCreateTasks;
        OnPullFromDesk = onPullFromDesk;
        Style = style;
        ScrollController = scrollController;
    }

    public IReadOnlyList<ScribeReadRowData> Rows { get; }
    public ISet<System.Guid> SelectedTaskIds { get; }
    public System.Action<System.Guid> OnToggleSelected { get; }
    /// <summary>Whether the Desk's own document has an eligible task to pull in (gates the empty-state button).</summary>
    public bool CanPullFromDesk { get; }
    /// <summary>Enters the Desk's local Editor through the dialog-owned lock-aware path.</summary>
    public System.Action OnCreateTasks { get; }
    public System.Action OnPullFromDesk { get; }
    public ScribeRowStyle Style { get; }
    public ScrollController ScrollController { get; }
    /// <summary>The dialog's row menu when the rows are the Desk's own document; null for a staged item's rows.</summary>
    public ScribeRowMenuHost? RowMenu { get; }

    public override Widget Build(BuildContext context)
    {
        var colors = Theme.Of(context).ColorScheme;
        if (Rows.Count == 0)
        {
            // The always-present Editor route precedes the conditional "Pull from Desk" action; the dialog owns both callbacks.
            var emptyChildren = new List<Widget>
            {
                new Text(
                    Lang.Get("scribe:scribe-assignment-stage-empty"),
                    new TextStyle { Color = colors.OnSurfaceVariant, SoftWrap = true, Align = TextAlignment.Center }),
                new Button(
                    child: new Text(Lang.Get("scribe:scribe-assignment-create-tasks"),
                        new TextStyle { FontSize = 14, Color = colors.OnPrimary, FontFamily = ScribeTaskFont.ButtonFamily }),
                    variant: ButtonVariant.Primary,
                    onTap: _ => OnCreateTasks()),
            };
            if (CanPullFromDesk)
            {
                emptyChildren.Add(new Button(
                    child: new Text(Lang.Get("scribe:scribe-assignment-pull-from-desk"),
                        new TextStyle { FontSize = 14, Color = colors.OnPrimary, FontFamily = ScribeTaskFont.ButtonFamily }),
                    variant: ButtonVariant.Primary,
                    onTap: _ => OnPullFromDesk()));
            }
            return new Center(child: new Column(
                spacing: 10f,
                mainAxisSize: MainAxisSize.Min,
                crossAxisAlignment: CrossAxisAlignment.Center,
                children: emptyChildren));
        }

        return new Scrollbar(
            controller: ScrollController,
            child: new SingleChildScrollView(
                controller: ScrollController,
                child: new Column(
                    spacing: 0,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    mainAxisSize: MainAxisSize.Min,
                    children: Rows.Select(r => (Widget)new ScribeAssignmentStageRow(
                        data: r, selected: SelectedTaskIds.Contains(r.TaskId), onToggleSelected: OnToggleSelected,
                        style: Style, rowMenu: RowMenu, key: new Gui.Widgets.Framework.ValueKey<System.Guid>(r.TaskId))).ToList())))
        { AutoHide = false };
    }
}

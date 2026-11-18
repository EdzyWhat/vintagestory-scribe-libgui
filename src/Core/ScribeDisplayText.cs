namespace Scribe.Core;

/// <summary>
/// The text a row shows for itself, used wherever a surface prints a row on one line (the Calendar's day boxes,
/// the reminder chat line): a Task's text, a Tracker's have / need counter followed by its item name, a Link's
/// label or item name. A Tracker has no text of its own, so its counter and item stand in for it.
/// </summary>
public static class ScribeDisplayText
{
    /// <summary>Composes the display text. <paramref name="itemName"/> is the resolved item or link name (the
    /// stored code when it does not resolve); <paramref name="have"/> is the carried or last-known count.</summary>
    public static string Compose(ScribeBlockKind kind, string? text, string? itemName, int have, int need) => kind switch
    {
        ScribeBlockKind.Tracker => string.IsNullOrEmpty(itemName) ? $"{have} / {need}" : $"{have} / {need} {itemName}",
        ScribeBlockKind.Link => string.IsNullOrEmpty(itemName) ? text ?? "" : itemName,
        _ => text ?? "",
    };
}

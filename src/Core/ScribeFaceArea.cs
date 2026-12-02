namespace Scribe.Core;

/// <summary>
/// Where a block's drawn face sits on its model, in model voxels (0 to 16 across the block) at the authored
/// orientation: <see cref="X"/> from the block's left edge and <see cref="Y"/> from its bottom, both seen from
/// the front, and <see cref="Depth"/> the distance of the face plane in front of the block's back.
/// </summary>
public readonly record struct ScribeFaceArea(float X, float Y, float Width, float Height, float Depth)
{
    /// <summary>The area, or null when it is missing or has no size (a width or height of zero or less, or a
    /// value that is not a number), in which case no face is drawn.</summary>
    public static ScribeFaceArea? TryCreate(float? x, float? y, float? width, float? height, float? depth)
    {
        if (x is not { } px || y is not { } py || width is not { } w || height is not { } h) return null;
        foreach (float v in new[] { px, py, w, h, depth ?? 0f })
            if (float.IsNaN(v) || float.IsInfinity(v)) return null;
        if (w <= 0f || h <= 0f) return null;
        return new ScribeFaceArea(px, py, w, h, depth ?? 0f);
    }
}

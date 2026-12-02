using System;
using Cairo;
using Gui.Rendering.Text;
using SkiaSharp;
using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Config;

namespace Scribe;

/// <summary>
/// One drawn Calendar face: a transparent texture holding the month and year, the day rectangles, the today
/// highlight and the task corner tabs. It is shared by every Calendar that shows the same face, so it holds no light
/// (the renderer shades it per draw) and does not depend on the GUI scale.
/// </summary>
internal sealed class ScribeCalendarFaceTexture : IDisposable
{
    /// <summary>Texture pixels per model voxel.</summary>
    internal const int PixelsPerVoxel = 32;

    /// <summary>The share of the way from <see cref="InkBase"/> to black that text and borders are drawn at.</summary>
    private const double InkBlackShare = 0.30;

    private static readonly (double R, double G, double B, double A) InkBase = (0.20, 0.13, 0.07, 0.95);

    private static readonly (double R, double G, double B, double A) Ink =
        (InkBase.R * (1 - InkBlackShare), InkBase.G * (1 - InkBlackShare), InkBase.B * (1 - InkBlackShare), InkBase.A);
    private static readonly (double R, double G, double B, double A) TodayFill = (1.00, 0.78, 0.18, 0.90);
    private static readonly (double R, double G, double B, double A) Dot = (0.08, 0.22, 0.70, 1.00);

    private readonly ICoreClientAPI capi;
    private LoadedTexture texture;

    private ScribeCalendarFaceTexture(ICoreClientAPI capi, LoadedTexture texture)
    {
        this.capi = capi;
        this.texture = texture;
    }

    internal int TextureId => texture.TextureId;

    internal static ScribeCalendarFaceTexture Create(ICoreClientAPI capi, ScribeCalendarFace face, ScribeFaceArea area)
    {
        int width = Math.Max(8, (int)MathF.Round(area.Width * PixelsPerVoxel));
        int height = Math.Max(8, (int)MathF.Round(area.Height * PixelsPerVoxel));

        using var surface = new ImageSurface(Format.Argb32, width, height);
        using (var ctx = new Context(surface))
        {
            DrawCells(ctx, face, width, height);
        }
        DrawText(surface, face, width, height);

        var loaded = new LoadedTexture(capi);
        capi.Gui.LoadOrUpdateCairoTexture(surface, true, ref loaded);
        return new ScribeCalendarFaceTexture(capi, loaded);
    }

    /// <summary>The bundled family every Calendar face is drawn in, regardless of the player's task font.</summary>
    internal const string FaceFont = "La Belle Aurore";

    /// <summary>The header band's text size, as a share of the band height, before shrinking to fit.</summary>
    private const double HeaderTextShare = 0.42;

    /// <summary>A day number's size as a share of the smaller cell side.</summary>
    private const double NumberTextShare = 0.38;

    /// <summary>Draws the header and the day numbers with Skia, directly into the surface's pixels, so the
    /// text uses the same registered typefaces as the rest of the mod's GUI (Cairo cannot see them).</summary>
    private static void DrawText(ImageSurface surface, ScribeCalendarFace face, int width, int height)
    {
        surface.Flush();
        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        using var bitmap = new SKBitmap();
        bitmap.InstallPixels(info, surface.DataPtr, surface.Stride);
        using var canvas = new SKCanvas(bitmap);
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = new SKColor((byte)(Ink.R * 255), (byte)(Ink.G * 255), (byte)(Ink.B * 255), (byte)(Ink.A * 255)),
        };
        var typeface = ResolveTypeface();

        DrawHeader(canvas, paint, typeface, face, width, height);
        if (face.ShowsNumbers)
        {
            for (int i = 0; i < face.Cells.Count; i++)
            {
                var cell = face.Cells[i];
                DrawCentred(canvas, paint, typeface, (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    Math.Min(cell.Width * width, cell.Height * height) * NumberTextShare,
                    cell.X * width, cell.Y * height, cell.Width * width, cell.Height * height);
            }
        }
        canvas.Flush();
        surface.MarkDirty();
    }

    /// <summary>The face's own family; the default family if it is not registered.</summary>
    private static SKTypeface ResolveTypeface()
    {
        return FontRegistry.GetCustomTypeface(FaceFont, Gui.Rendering.Text.FontWeight.Bold)
            ?? FontRegistry.GetCustomTypeface(ScribeTaskFont.DefaultFamily, Gui.Rendering.Text.FontWeight.Bold)
            ?? SKTypeface.Default;
    }

    private static void DrawHeader(SKCanvas canvas, SKPaint paint, SKTypeface typeface, ScribeCalendarFace face,
        int width, int height)
    {
        string text = Lang.Get("scribe:calendar-month-title", ScribeWorldCalendar.MonthName(face.Month), face.Year);
        var band = face.Header;
        double bandWidth = band.Width * width * 0.96;
        double bandHeight = band.Height * height;

        double size = bandHeight * HeaderTextShare;
        using (var probe = new SKFont(typeface, (float)size))
        {
            float measured = probe.MeasureText(text);
            if (measured > bandWidth && measured > 0) size *= bandWidth / measured;
        }
        DrawCentred(canvas, paint, typeface, text, size, band.X * width, band.Y * height, band.Width * width, bandHeight);
    }

    private static void DrawCentred(SKCanvas canvas, SKPaint paint, SKTypeface typeface, string text, double size,
        double x, double y, double w, double h)
    {
        using var font = new SKFont(typeface, (float)size) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        font.MeasureText(text, out SKRect bounds);
        float left = (float)(x + (w - bounds.Width) / 2 - bounds.Left);
        float baseline = (float)(y + (h - bounds.Height) / 2 - bounds.Top);
        canvas.DrawText(text, left, baseline, font, paint);
    }

    private static void DrawCells(Context ctx, ScribeCalendarFace face, int width, int height)
    {
        double line = Math.Max(1, Math.Min(width, height) / 96.0);
        for (int i = 0; i < face.Cells.Count; i++)
        {
            var cell = face.Cells[i];
            double x = cell.X * width;
            double y = cell.Y * height;
            double w = cell.Width * width;
            double h = cell.Height * height;
            bool today = i + 1 == face.Today;

            ctx.Rectangle(x, y, w, h);
            if (today)
            {
                ctx.SetSourceRGBA(TodayFill.R, TodayFill.G, TodayFill.B, TodayFill.A);
                ctx.FillPreserve();
            }
            ctx.SetSourceRGBA(Ink.R, Ink.G, Ink.B, Ink.A);
            ctx.LineWidth = today ? line * 2 : line;
            ctx.Stroke();

            if (!face.IsMarked(i + 1)) continue;
            double leg = Math.Max(2, face.DotWidth * width);
            double inset = ctx.LineWidth / 2;
            double right = x + w - inset;
            double top = y + inset;
            ctx.SetSourceRGBA(Dot.R, Dot.G, Dot.B, Dot.A);
            ctx.MoveTo(right - leg, top);
            ctx.LineTo(right, top);
            ctx.LineTo(right, top + leg);
            ctx.ClosePath();
            ctx.Fill();
        }
    }

    public void Dispose()
    {
        texture.Dispose();
    }
}

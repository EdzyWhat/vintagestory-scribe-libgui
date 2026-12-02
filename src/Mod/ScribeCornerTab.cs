using Gui.Core.Framework;         // RenderObject, RenderObjectWidget
using Gui.Rendering;              // PaintingContext
using Gui.Widgets.Framework;      // RenderObjectWidget's own namespace
using OpenTK.Mathematics;         // Vector2, Vector4
using SkiaSharp;                  // SKPath

namespace Scribe;

/// <summary>
/// A small filled right triangle that marks the top-right corner of its box, used to show that a Calendar
/// day holds at least one task. A leaf that lays itself out to its fixed size and takes no pointer input.
/// </summary>
internal sealed class ScribeCornerTab : RenderObjectWidget
{
    private readonly float size;
    private readonly Vector4 color;

    public ScribeCornerTab(float size, Vector4 color)
    {
        this.size = size;
        this.color = color;
    }

    public override RenderObject CreateRenderObject() => new CornerTabRender();

    public override void UpdateRenderObject(RenderObject renderObject) =>
        ((CornerTabRender)renderObject).Configure(size, color);

    private sealed class CornerTabRender : RenderObject
    {
        private float size;
        private Vector4 color;

        public override bool IsHitTestTarget => false;

        public void Configure(float size, Vector4 color)
        {
            this.size = size;
            this.color = color;
        }

        protected override void PerformLayout() => Size = Constraints.Constrain(new Vector2(size, size));

        protected override void PaintInternal(PaintingContext context)
        {
            var canvas = context.Canvas;
            if (canvas is null) return;

            var paint = context.SharedPaint;
            var previousColor = paint.Color;
            var previousStyle = paint.Style;
            var previousShader = paint.Shader;

            paint.Style = SKPaintStyle.Fill;
            paint.Shader = null;
            paint.Color = new SKColor(
                (byte)(color.X * 255f), (byte)(color.Y * 255f), (byte)(color.Z * 255f), (byte)(color.W * 255f));

            using var path = new SKPath();
            path.MoveTo(0f, 0f);
            path.LineTo(Size.X, 0f);
            path.LineTo(Size.X, Size.Y);
            path.Close();
            canvas.DrawPath(path, paint);

            paint.Shader = previousShader;
            paint.Style = previousStyle;
            paint.Color = previousColor;
        }
    }
}

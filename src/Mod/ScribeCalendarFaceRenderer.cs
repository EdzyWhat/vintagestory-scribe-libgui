using System;
using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace Scribe;

/// <summary>
/// Draws one placed Calendar's face: a single quad just in front of the model's flat paper area, textured
/// with the shared face texture and shaded by the block's light. The structure follows the vanilla Sign
/// renderer. Every callback catches its own failures so a bad face never reaches the game.
/// </summary>
internal sealed class ScribeCalendarFaceRenderer : IRenderer
{
    private const double FaceRenderOrder = 1.2;
    private const int Range = 24;

    private readonly ICoreClientAPI capi;
    private readonly ScribeCalendarFaces faces;
    private readonly BlockEntityScribeCalendar host;
    private readonly ScribeFaceArea area;
    private readonly Matrixf modelMatrix = new();

    private bool stale = true;
    private int seenGeneration = -1;
    private ScribeCalendarFace? face;
    private ScribeCalendarFaceTexture? texture;
    private bool disposed;

    public double RenderOrder => FaceRenderOrder;

    public int RenderRange => Range;

    internal ScribeCalendarFaceRenderer(ICoreClientAPI capi, ScribeCalendarFaces faces, BlockEntityScribeCalendar host,
        ScribeFaceArea area)
    {
        this.capi = capi;
        this.faces = faces;
        this.host = host;
        this.area = area;
        faces.Register(this);
        capi.Event.RegisterRenderer(this, EnumRenderStage.Opaque, "scribecalendarface");
    }

    /// <summary>The document changed: recompute the key on the next render.</summary>
    internal void MarkStale() => stale = true;

    /// <summary>Frees the texture of a face that is out of range, so far calendars hold none.</summary>
    internal void ReleaseWhenFar(double x, double y, double z)
    {
        var pos = host.Pos;
        double dx = pos.X + 0.5 - x, dy = pos.Y + 0.5 - y, dz = pos.Z + 0.5 - z;
        if (dx * dx + dy * dy + dz * dz > (Range + 8.0) * (Range + 8.0)) ReleaseTexture();
    }

    public void OnRenderFrame(float deltaTime, EnumRenderStage stage)
    {
        if (disposed) return;
        try
        {
            Draw(deltaTime);
        }
        catch (Exception ex)
        {
            faces.LogOnce("draw", ex);
        }
    }

    private void Draw(float deltaTime)
    {
        var pos = host.Pos;
        if (!capi.Render.DefaultFrustumCuller.SphereInFrustum(pos.X + 0.5, pos.InternalY + 0.5, pos.Z + 0.5, 1)) return;

        double angle = host.MeshAngleRad;
        double sin = Math.Sin(angle), cos = Math.Cos(angle);
        double planeOffset = area.Depth / 16.0 - 0.5;
        Vec3d camPos = capi.World.Player.Entity.CameraPos;

        // The face shows on the model's front only: skip it when the camera is behind its plane.
        double planeX = pos.X + 0.5 + sin * planeOffset;
        double planeZ = pos.Z + 0.5 + cos * planeOffset;
        if ((camPos.X - planeX) * sin + (camPos.Z - planeZ) * cos <= 0) return;

        faces.BeginFrame(deltaTime);
        if (!Refresh()) return;

        var rpi = capi.Render;
        rpi.GlToggleBlend(true, EnumBlendMode.PremultipliedAlpha);
        rpi.GlDisableCullFace();
        var prog = rpi.PreparedStandardShader(pos.X, pos.InternalY, pos.Z);
        try
        {
            prog.ViewMatrix = rpi.CameraMatrixOriginf;
            prog.ProjectionMatrix = rpi.CurrentProjectionMatrix;
            prog.NormalShaded = 0;
            prog.ExtraGodray = 0;
            prog.SsaoAttn = 0;
            prog.AlphaTest = 0.05f;
            prog.OverlayOpacity = 0;
            prog.RgbaLightIn = capi.World.BlockAccessor.GetLightRGBs(pos);
            prog.Tex2D = texture!.TextureId;
            prog.ModelMatrix = modelMatrix
                .Identity()
                .Translate(pos.X - camPos.X + 0.5, pos.InternalY - camPos.Y, pos.Z - camPos.Z + 0.5)
                .RotateY((float)angle)
                .Translate((area.X + area.Width / 2f) / 16f - 0.5f, (area.Y + area.Height / 2f) / 16f, (float)planeOffset)
                .Scale(0.5f * area.Width / 16f, 0.5f * area.Height / 16f, 1f)
                .Values;
            rpi.RenderMesh(faces.QuadMesh);
        }
        finally
        {
            prog.Stop();
            rpi.GlToggleBlend(true, EnumBlendMode.Standard);
        }
    }

    /// <summary>Brings the face and its texture up to date; false while there is nothing to draw yet.</summary>
    private bool Refresh()
    {
        if (stale || seenGeneration != faces.DateGeneration)
        {
            stale = false;
            seenGeneration = faces.DateGeneration;
            var world = capi.World;
            var next = ScribeCalendarFace.Build(host.Document.Blocks, ScribeWorldCalendar.Today(world),
                ScribeWorldCalendar.Shape(world), Lang.CurrentLocale);
            if (face is null || !face.Key.Equals(next.Key)) ReleaseTexture();
            face = next;
        }

        if (texture is null && face is not null)
        {
            texture = faces.Acquire(face, area);
            heldKey = texture is null ? null : face.Key;
        }
        return texture is not null;
    }

    private ScribeCalendarFaceKey? heldKey;

    private void ReleaseTexture()
    {
        if (heldKey is null) return;
        faces.Release(heldKey);
        heldKey = null;
        texture = null;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        capi.Event.UnregisterRenderer(this, EnumRenderStage.Opaque);
        ReleaseTexture();
        faces.Unregister(this);
    }
}

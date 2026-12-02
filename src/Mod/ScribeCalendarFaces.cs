using System;
using System.Collections.Generic;
using Scribe.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace Scribe;

/// <summary>
/// The client-side services every Calendar face shares: the texture cache, the per-frame creation budget, the
/// quad mesh, and one once-a-second check of the world's date that tells the faces to recompute. Created on
/// the client only.
/// </summary>
internal sealed class ScribeCalendarFaces : IDisposable
{
    /// <summary>The most face textures created in one frame (the vanilla Sign's cap).</summary>
    private const int MaxCreatesPerFrame = 32;

    private const int DateCheckIntervalMs = 1000;

    private readonly ICoreClientAPI capi;
    private readonly ScribeRefCountedCache<ScribeCalendarFaceKey, ScribeCalendarFaceTexture> cache = new();
    private readonly ScribePerFrameBudget budget = new(MaxCreatesPerFrame);
    private readonly HashSet<ScribeCalendarFaceRenderer> renderers = new();
    private readonly HashSet<string> loggedKinds = new();
    private long tickListenerId;
    private ScribeDate? lastToday;
    private float lastFrameDelta = -1f;

    /// <summary>Bumped when the world's date changes; each face recomputes its key when it sees a new value.</summary>
    internal int DateGeneration { get; private set; }

    internal MeshRef QuadMesh { get; }

    internal ScribeCalendarFaces(ICoreClientAPI capi)
    {
        this.capi = capi;
        var quad = QuadMeshUtil.GetQuad();
        quad.Uv = new[] { 0f, 1f, 1f, 1f, 1f, 0f, 0f, 0f };
        quad.Rgba = new byte[4 * 4];
        quad.Rgba.Fill((byte)255);
        QuadMesh = capi.Render.UploadMesh(quad);
        capi.Event.LeaveWorld += OnLeaveWorld;
    }

    internal void Register(ScribeCalendarFaceRenderer renderer)
    {
        renderers.Add(renderer);
        if (tickListenerId == 0) tickListenerId = capi.Event.RegisterGameTickListener(OnDateCheck, DateCheckIntervalMs);
    }

    internal void Unregister(ScribeCalendarFaceRenderer renderer)
    {
        renderers.Remove(renderer);
        if (renderers.Count == 0 && tickListenerId != 0)
        {
            capi.Event.UnregisterGameTickListener(tickListenerId);
            tickListenerId = 0;
            lastToday = null;
        }
    }

    /// <summary>Starts a frame's budget once, however many faces render in it.</summary>
    internal void BeginFrame(float deltaTime)
    {
        if (lastFrameDelta == deltaTime) return;
        lastFrameDelta = deltaTime;
        budget.NextFrame();
    }

    /// <summary>The shared texture for <paramref name="face"/>: an existing one, a new one if the frame's budget
    /// allows, or null while this face waits for its turn.</summary>
    internal ScribeCalendarFaceTexture? Acquire(ScribeCalendarFace face, ScribeFaceArea area)
    {
        if (!cache.Contains(face.Key) && !budget.TryTake()) return null;
        return cache.Acquire(face.Key, () => ScribeCalendarFaceTexture.Create(capi, face, area));
    }

    internal void Release(ScribeCalendarFaceKey key) => cache.Release(key);

    /// <summary>Logs the first failure of each kind and nothing after it, so a failing face cannot flood the log.</summary>
    internal void LogOnce(string kind, Exception ex)
    {
        if (loggedKinds.Add(kind)) capi.Logger.Warning("[scribe] Calendar face {0} failed: {1}", kind, ex);
    }

    private void OnDateCheck(float dt)
    {
        var today = ScribeWorldCalendar.Today(capi.World);
        if (lastToday != today)
        {
            if (lastToday is not null) DateGeneration++;
            lastToday = today;
        }

        var player = capi.World.Player?.Entity;
        if (player is null) return;
        foreach (var renderer in renderers) renderer.ReleaseWhenFar(player.Pos.X, player.Pos.Y, player.Pos.Z);
    }

    private void OnLeaveWorld()
    {
        foreach (var renderer in new List<ScribeCalendarFaceRenderer>(renderers)) renderer.Dispose();
        cache.Clear();
    }

    public void Dispose()
    {
        capi.Event.LeaveWorld -= OnLeaveWorld;
        OnLeaveWorld();
        if (tickListenerId != 0) capi.Event.UnregisterGameTickListener(tickListenerId);
        QuadMesh.Dispose();
    }
}

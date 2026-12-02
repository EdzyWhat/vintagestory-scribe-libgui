namespace Scribe.Core;

/// <summary>
/// A cache that hands the same value to every holder of an equal key and disposes it when the last holder
/// releases it. The Mod layer uses it for the Calendar faces' GPU textures; the cache itself knows nothing
/// about the game.
/// </summary>
public sealed class ScribeRefCountedCache<TKey, TValue> where TKey : notnull where TValue : IDisposable
{
    private sealed class Entry
    {
        public required TValue Value { get; init; }
        public int Holders;
    }

    private readonly Dictionary<TKey, Entry> entries = new();

    /// <summary>How many distinct values are held.</summary>
    public int Count => entries.Count;

    /// <summary>The value for <paramref name="key"/>, created by <paramref name="create"/> on first use, with one
    /// more holder. The caller releases it with the same key.</summary>
    public TValue Acquire(TKey key, Func<TValue> create)
    {
        if (!entries.TryGetValue(key, out var entry))
        {
            entry = new Entry { Value = create() };
            entries[key] = entry;
        }
        entry.Holders++;
        return entry.Value;
    }

    /// <summary>Whether a value for <paramref name="key"/> already exists, so acquiring it creates nothing.</summary>
    public bool Contains(TKey key) => entries.ContainsKey(key);

    /// <summary>Drops one holder of <paramref name="key"/> and disposes the value when none is left. An unknown
    /// key is ignored.</summary>
    public void Release(TKey key)
    {
        if (!entries.TryGetValue(key, out var entry)) return;
        if (--entry.Holders > 0) return;
        entries.Remove(key);
        entry.Value.Dispose();
    }

    /// <summary>Disposes every value, whatever its holders.</summary>
    public void Clear()
    {
        foreach (var entry in entries.Values) entry.Value.Dispose();
        entries.Clear();
    }
}

/// <summary>Counts how many things may be created in one frame; the caller resets it at the start of each frame.</summary>
public sealed class ScribePerFrameBudget
{
    private readonly int limit;
    private int used;

    public ScribePerFrameBudget(int limit)
    {
        this.limit = Math.Max(0, limit);
    }

    /// <summary>Takes one unit if any is left this frame.</summary>
    public bool TryTake()
    {
        if (used >= limit) return false;
        used++;
        return true;
    }

    /// <summary>Starts a new frame with the whole budget available.</summary>
    public void NextFrame() => used = 0;
}

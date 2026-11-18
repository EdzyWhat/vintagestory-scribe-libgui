namespace Scribe.Core;

/// <summary>The time of day a reminder starts, a fixed fraction of the world's day (not real daylight).</summary>
public enum ScribeReminderTime
{
    Dawn = 0,
    Noon = 1,
    Dusk = 2,
    Midnight = 3,
}

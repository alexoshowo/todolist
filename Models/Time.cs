using System.Text.Json.Serialization;

namespace todolist;

/// <summary>Records one period of time spent working on a task.</summary>
public sealed class Time
{
    public DateTime StartedAt { get; private set; }
    public TimeSpan Duration { get; private set; }
    public string Note { get; private set; }

    [JsonConstructor]
    public Time(DateTime startedAt, TimeSpan duration, string note)
    {
        if (duration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Tracked time must be greater than zero.");
        }

        StartedAt = startedAt;
        Duration = duration;
        Note = note ?? string.Empty;
    }

    public void AddDuration(TimeSpan additionalTime)
    {
        if (additionalTime <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(additionalTime), "Added time must be greater than zero.");
        }

        Duration = Duration.Add(additionalTime);
    }

    public void ChangeNote(string newNote)
    {
        Note = newNote ?? string.Empty;
    }
}

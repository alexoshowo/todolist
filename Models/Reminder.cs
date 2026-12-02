using System.Text.Json.Serialization;

namespace todolist;

/// <summary>Stores a reminder time and whether the reminder has been sent.</summary>
public sealed class Reminder
{
    public DateTime RemindAt { get; private set; }
    public bool IsSent { get; private set; }

    public Reminder(DateTime remindAt)
        : this(remindAt, false)
    {
    }

    [JsonConstructor]
    public Reminder(DateTime remindAt, bool isSent)
    {
        RemindAt = remindAt;
        IsSent = isSent;
    }

    public bool IsDue(DateTime currentTime)
    {
        return !IsSent && currentTime >= RemindAt;
    }

    public void MarkAsSent()
    {
        IsSent = true;
    }

    public void Reschedule(DateTime newRemindAt)
    {
        RemindAt = newRemindAt;
        IsSent = false;
    }
}

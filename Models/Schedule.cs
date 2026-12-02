using System.Text.Json.Serialization;

namespace todolist;

/// <summary>Stores when work on a task is planned to start and finish.</summary>
public sealed class Schedule
{
    public DateTime PlannedStart { get; private set; }
    public DateTime? PlannedEnd { get; private set; }

    [JsonConstructor]
    public Schedule(DateTime plannedStart, DateTime? plannedEnd)
    {
        ValidateDates(plannedStart, plannedEnd);
        PlannedStart = plannedStart;
        PlannedEnd = plannedEnd;
    }

    public void Reschedule(DateTime newStart, DateTime? newEnd)
    {
        ValidateDates(newStart, newEnd);
        PlannedStart = newStart;
        PlannedEnd = newEnd;
    }

    public bool HasStarted(DateTime currentTime)
    {
        return currentTime >= PlannedStart;
    }

    private static void ValidateDates(DateTime start, DateTime? end)
    {
        if (end.HasValue && end.Value < start)
        {
            throw new ArgumentException("The planned end must be after the planned start.", nameof(end));
        }
    }
}

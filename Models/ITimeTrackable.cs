namespace todolist.Models;

public interface ITimeTrackable
{
    Time AddTime(DateTime startedAt, TimeSpan duration, string? note = null);
    TimeSpan GetTotalTimeSpent();
}

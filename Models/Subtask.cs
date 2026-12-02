using System.Text.Json.Serialization;

namespace todolist;

/// <summary>A task that is stored as a smaller part of another task.</summary>
public sealed class Subtask : Task
{
    public Subtask(string title, string? description = null, TaskPriority priority = TaskPriority.Medium)
        : base(title, description, priority)
    {
    }

    [JsonConstructor]
    public Subtask(
        string title,
        string? description,
        TaskPriority priority,
        TaskStatus status,
        DateTime createdAt,
        DateTime? dueDate,
        List<Tag>? tags,
        Project? project,
        Schedule? schedule,
        List<Subtask>? subtasks,
        List<Time>? times,
        List<Reminder>? reminders)
        : base(
            title,
            description,
            priority,
            status,
            createdAt,
            dueDate,
            tags,
            project,
            schedule,
            subtasks,
            times,
            reminders)
    {
    }
}

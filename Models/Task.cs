using System.Text.Json.Serialization;

namespace todolist.Models;

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public enum TaskStatus
{
    Open,
    Completed
}

public class Task : ICompletable, ITimeTrackable
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DueDate { get; private set; }
    public List<Tag> Tags { get; private set; }
    public Project? Project { get; private set; }
    public Schedule? Schedule { get; private set; }
    public List<Subtask> Subtasks { get; private set; }
    public List<Time> Times { get; private set; }
    public List<Reminder> Reminders { get; private set; }

    [JsonIgnore]
    public bool IsCompleted => Status == TaskStatus.Completed;

    public Task(string title, string? description, TaskPriority priority = TaskPriority.Medium, DateTime? dueDate = null)
        : this(
            title,
            description ?? string.Empty,
            priority,
            TaskStatus.Open,
            DateTime.Now,
            dueDate,
            new List<Tag>(),
            null,
            null,
            new List<Subtask>(),
            new List<Time>(),
            new List<Reminder>())
    {
    }

    [JsonConstructor]
    public Task(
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
    {
        Title = RequireText(title, nameof(title));
        Description = description ?? string.Empty;
        Priority = priority;
        Status = status;
        CreatedAt = createdAt;
        DueDate = dueDate;
        Project = project;
        Schedule = schedule;
        Tags = new List<Tag>();
        Subtasks = new List<Subtask>();
        Times = new List<Time>();
        Reminders = new List<Reminder>();

        if (tags != null)
        {
            foreach (Tag tag in tags)
            {
                AddTag(tag.Name);
            }
        }

        if (subtasks != null)
        {
            foreach (Subtask subtask in subtasks)
            {
                Subtasks.Add(subtask);
            }
        }

        if (times != null)
        {
            foreach (Time timeEntry in times)
            {
                Times.Add(timeEntry);
            }
        }

        if (reminders != null)
        {
            foreach (Reminder reminder in reminders)
            {
                Reminders.Add(reminder);
            }
        }
    }

    public void Edit(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        Title = RequireText(title, nameof(title));
        Description = description ?? string.Empty;
        Priority = priority;
        DueDate = dueDate;
    }

    public void Complete()
    {
        Status = TaskStatus.Completed;
    }

    public void Reopen()
    {
        Status = TaskStatus.Open;
    }

    public void SetCompletionStatus(bool isCompleted)
    {
        if (isCompleted)
        {
            Complete();
        }
        else
        {
            Reopen();
        }
    }

    public void AddTag(string name)
    {
        Tag newTag = new Tag(name);

        foreach (Tag existingTag in Tags)
        {
            if (string.Equals(existingTag.Name, newTag.Name, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        Tags.Add(newTag);
    }

    public bool RemoveTag(string name)
    {
        string trimmedName = name.Trim();
        for (int index = 0; index < Tags.Count; index++)
        {
            Tag existingTag = Tags[index];

            if (string.Equals(existingTag.Name, trimmedName, StringComparison.OrdinalIgnoreCase))
            {
                Tags.RemoveAt(index);
                return true;
            }
        }

        return false;
    }

    public void SetTags(IEnumerable<string> names)
    {
        Tags = new List<Tag>();
        foreach (string name in names)
        {
            AddTag(name);
        }
    }

    public void AssignProject(Project? project)
    {
        Project = project;
    }

    public void SetSchedule(Schedule? schedule)
    {
        Schedule = schedule;
    }

    public Subtask AddSubtask(string title, string? description = null)
    {
        Subtask subtask = new Subtask(title, description ?? string.Empty, TaskPriority.Medium);
        Subtasks.Add(subtask);
        return subtask;
    }

    public bool RemoveSubtask(Subtask subtask)
    {
        return Subtasks.Remove(subtask);
    }

    public Time AddTime(DateTime startedAt, TimeSpan duration, string? note = null)
    {
        Time timeEntry = new Time(startedAt, duration, note ?? string.Empty);
        Times.Add(timeEntry);
        return timeEntry;
    }

    public Reminder AddReminder(DateTime remindAt)
    {
        Reminder reminder = new Reminder(remindAt);
        Reminders.Add(reminder);
        return reminder;
    }

    public TimeSpan GetTotalTimeSpent()
    {
        TimeSpan totalTime = TimeSpan.Zero;

        foreach (Time timeEntry in Times)
        {
            totalTime = totalTime.Add(timeEntry.Duration);
        }

        return totalTime;
    }

    public override string ToString()
    {
        string dueDateText = DueDate.HasValue
            ? $" | due {DueDate.Value:yyyy-MM-dd}"
            : string.Empty;

        string tagsText = Tags.Count > 0
            ? $" | tags: {string.Join(", ", Tags)}"
            : string.Empty;

        string descriptionText = string.IsNullOrWhiteSpace(Description)
            ? string.Empty
            : $" — {Description}";

        return $"[{Status}] {Title} (priority: {Priority}){dueDateText}{tagsText}{descriptionText}";
    }

    private static string RequireText(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A task title is required.", name);
        }

        return value.Trim();
    }
}

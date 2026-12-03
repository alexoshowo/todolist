using todolist.Models;
using todolist.Storage;
using Task = todolist.Models.Task;
using TaskStatus = todolist.Models.TaskStatus;

namespace todolist.Services;

public sealed class TaskService : ITaskService
{
    private readonly ITaskStorage _storage;
    private readonly List<Task> _tasks;

    public TaskService(ITaskStorage storage, IEnumerable<Task>? initialTasks = null)
    {
        _storage = storage;
        _tasks = initialTasks is null ? new List<Task>() : new List<Task>(initialTasks);
    }

    public IReadOnlyList<Task> GetAllTasks() => _tasks.AsReadOnly();

    public Task AddTask(
        string title,
        string? description,
        TaskPriority priority = TaskPriority.Medium,
        DateTime? dueDate = null,
        IEnumerable<string>? tags = null)
    {
        Task task = new Task(title, description, priority, dueDate);
        if (tags != null)
        {
            task.SetTags(tags);
        }

        _tasks.Add(task);
        return task;
    }

    public void UpdateTask(
        Task task,
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDate,
        IEnumerable<string>? tags = null)
    {
        task.Edit(title, description, priority, dueDate);
        if (tags != null)
        {
            task.SetTags(tags);
        }
    }

    public void SetCompletionStatus(ICompletable item, bool isCompleted)
    {
        item.SetCompletionStatus(isCompleted);
    }

    public bool DeleteTask(Task task)
    {
        return _tasks.Remove(task);
    }

    public Task? FindByTitle(string title)
    {
        string trimmedTitle = title.Trim();
        return _tasks.Find(task =>
            string.Equals(task.Title, trimmedTitle, StringComparison.OrdinalIgnoreCase));
    }

    public List<Task> Search(string text)
    {
        List<Task> matches = new List<Task>();
        foreach (Task task in _tasks)
        {
            bool titleMatches = task.Title.Contains(text, StringComparison.OrdinalIgnoreCase);
            bool descriptionMatches = task.Description.Contains(text, StringComparison.OrdinalIgnoreCase);
            bool tagMatches = task.Tags.Exists(tag =>
                tag.Name.Contains(text, StringComparison.OrdinalIgnoreCase));

            if (titleMatches || descriptionMatches || tagMatches)
            {
                matches.Add(task);
            }
        }

        return matches;
    }

    public List<Task> GetTasksByStatus(TaskStatus status)
    {
        List<Task> matches = new List<Task>();
        foreach (Task task in _tasks)
        {
            if (task.Status == status)
            {
                matches.Add(task);
            }
        }

        return matches;
    }

    public void Save()
    {
        _storage.Save(_tasks);
    }
}

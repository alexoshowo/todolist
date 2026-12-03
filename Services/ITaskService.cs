using todolist.Models;
using Task = todolist.Models.Task;
using TaskStatus = todolist.Models.TaskStatus;

namespace todolist.Services;

public interface ITaskService
{
    IReadOnlyList<Task> GetAllTasks();
    Task AddTask(
        string title,
        string? description,
        TaskPriority priority = TaskPriority.Medium,
        DateTime? dueDate = null,
        IEnumerable<string>? tags = null);
    void UpdateTask(
        Task task,
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDate,
        IEnumerable<string>? tags = null);
    void SetCompletionStatus(ICompletable item, bool isCompleted);
    bool DeleteTask(Task task);
    Task? FindByTitle(string title);
    List<Task> Search(string text);
    List<Task> GetTasksByStatus(TaskStatus status);
    void Save();
}

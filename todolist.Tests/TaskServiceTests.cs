using todolist.Models;
using todolist.Services;
using todolist.Storage;
using Task = todolist.Models.Task;
using TaskStatus = todolist.Models.TaskStatus;

namespace todolist.Tests;

public class TaskServiceTests
{
    private sealed class InMemoryTaskStorage : ITaskStorage
    {
        public List<Task> SavedTasks { get; private set; } = new();

        public List<Task> Load() => new(SavedTasks);

        public void Save(IEnumerable<Task> tasks)
        {
            SavedTasks = new List<Task>(tasks);
        }
    }

    [Fact]
    public void AddUpdateCompleteAndDelete_ManageTasksCorrectly()
    {
        var storage = new InMemoryTaskStorage();
        var service = new TaskService(storage);

        var task = service.AddTask("Write tests", "xUnit suite", TaskPriority.High, null, ["testing"]);
        Assert.Single(service.GetAllTasks());

        service.UpdateTask(task, "Write unit tests", "Full coverage", TaskPriority.Medium, null, ["xunit", "ci"]);
        Assert.Equal("Write unit tests", task.Title);
        Assert.Equal(TaskPriority.Medium, task.Priority);
        Assert.Equal(2, task.Tags.Count);

        service.SetCompletionStatus(task, true);
        Assert.True(task.IsCompleted);

        service.Save();
        Assert.Single(storage.SavedTasks);

        Assert.True(service.DeleteTask(task));
        Assert.Empty(service.GetAllTasks());
    }

    [Fact]
    public void FindByTitle_IsTrimmedAndCaseInsensitive()
    {
        var service = new TaskService(new InMemoryTaskStorage());
        var expected = service.AddTask("Deploy API", null);

        Assert.Equal(expected, service.FindByTitle("  deploy api "));
        Assert.Null(service.FindByTitle("Nonexistent"));
    }

    [Fact]
    public void Search_MatchesTitleDescriptionAndTags()
    {
        var service = new TaskService(new InMemoryTaskStorage());
        var t1 = service.AddTask("Fix login", "OAuth issue", TaskPriority.High, null, ["auth"]);
        var t2 = service.AddTask("Write docs", "API guide", TaskPriority.Low, null, ["documentation"]);
        var t3 = service.AddTask("Refactor", "Clean up", TaskPriority.Medium, null, ["login-flow"]);

        var loginMatches = service.Search("LOGIN");
        Assert.Equal(2, loginMatches.Count);
        Assert.Contains(t1, loginMatches);
        Assert.Contains(t3, loginMatches);

        var guideMatches = service.Search("guide");
        Assert.Single(guideMatches);
        Assert.Equal(t2, guideMatches[0]);
    }

    [Fact]
    public void GetTasksByStatus_FiltersOpenAndCompleted()
    {
        var service = new TaskService(new InMemoryTaskStorage());
        var openTask = service.AddTask("Open task", null);
        var doneTask = service.AddTask("Done task", null);
        service.SetCompletionStatus(doneTask, true);

        var open = service.GetTasksByStatus(TaskStatus.Open);
        var completed = service.GetTasksByStatus(TaskStatus.Completed);

        Assert.Single(open);
        Assert.Equal(openTask, open[0]);
        Assert.Single(completed);
        Assert.Equal(doneTask, completed[0]);
    }

    [Fact]
    public void ServiceInterfaces_SupportPolymorphicTaskAndSubtaskCompletion()
    {
        ITaskStorage storage = new InMemoryTaskStorage();
        ITaskService service = new TaskService(storage);

        var task = service.AddTask("Parent", null);
        var subtask = task.AddSubtask("Child");

        service.SetCompletionStatus(task, true);
        service.SetCompletionStatus(subtask, true);

        Assert.True(task.IsCompleted);
        Assert.True(subtask.IsCompleted);
    }
}

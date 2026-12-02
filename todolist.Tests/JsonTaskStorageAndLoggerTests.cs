using todolist.Models;
using todolist.Services;
using todolist.Storage;
using Task = todolist.Models.Task;
using TaskStatus = todolist.Models.TaskStatus;

namespace todolist.Tests;

public class JsonTaskStorageAndLoggerTests : IDisposable
{
    private readonly string _tempDir;

    public JsonTaskStorageAndLoggerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"todolist-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void Load_ReturnsEmptyList_WhenFileDoesNotExist()
    {
        var storage = new JsonTaskStorage(Path.Combine(_tempDir, "missing.json"));
        var tasks = storage.Load();

        Assert.Empty(tasks);
    }

    [Fact]
    public void SaveAndLoad_RoundTripsFullTaskGraph()
    {
        var filePath = Path.Combine(_tempDir, "nested", "tasks.json");
        var storage = new JsonTaskStorage(filePath);

        var task = new Task("Release", "Ship v1", TaskPriority.High, new DateTime(2026, 12, 31));
        task.AddTag("release");
        task.AssignProject(new Project("Core", "Main app", new Area("Work", "Engineering")));
        task.SetSchedule(new Schedule(new DateTime(2026, 12, 1), new DateTime(2026, 12, 20)));
        task.AddSubtask("Tag commit", "v1.0.0");
        task.AddTime(new DateTime(2026, 12, 2, 12, 0, 0), TimeSpan.FromMinutes(45), "Prep");
        task.AddReminder(new DateTime(2026, 12, 30, 9, 0, 0));
        task.Complete();

        storage.Save([task]);
        var loaded = storage.Load();

        Assert.Single(loaded);
        var restored = loaded[0];
        Assert.Equal("Release", restored.Title);
        Assert.Equal("Ship v1", restored.Description);
        Assert.Equal(TaskPriority.High, restored.Priority);
        Assert.Equal(TaskStatus.Completed, restored.Status);
        Assert.Single(restored.Tags);
        Assert.Equal("release", restored.Tags[0].Name);
        Assert.NotNull(restored.Project);
        Assert.Equal("Core", restored.Project!.Name);
        Assert.Equal("Work", restored.Project.Area?.Name);
        Assert.NotNull(restored.Schedule);
        Assert.Single(restored.Subtasks);
        Assert.Single(restored.Times);
        Assert.Equal(TimeSpan.FromMinutes(45), restored.GetTotalTimeSpent());
        Assert.Single(restored.Reminders);
    }

    [Fact]
    public void AppLogger_WritesInfoAndErrorEntries()
    {
        var logPath = Path.Combine(_tempDir, "logs", "app.log");
        var logger = new AppLogger(logPath);

        logger.Info("Started");
        logger.Error("Something failed");

        var content = File.ReadAllText(logPath);
        Assert.Contains("[INFO] Started", content);
        Assert.Contains("[ERROR] Something failed", content);
    }
}

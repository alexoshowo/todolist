using todolist.Models;
using Task = todolist.Models.Task;
using TaskStatus = todolist.Models.TaskStatus;

namespace todolist.Tests;

public class TaskTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsArgumentException_WhenTitleIsEmptyOrWhitespace(string title)
    {
        Assert.Throws<ArgumentException>(() => new Task(title, "desc"));
    }

    [Fact]
    public void Constructor_TrimsTitleAndInitializesDefaults()
    {
        var dueDate = new DateTime(2026, 12, 31);
        var task = new Task("  Buy groceries  ", null, TaskPriority.High, dueDate);

        Assert.Equal("Buy groceries", task.Title);
        Assert.Equal(string.Empty, task.Description);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal(TaskStatus.Open, task.Status);
        Assert.False(task.IsCompleted);
        Assert.Equal(dueDate, task.DueDate);
        Assert.Empty(task.Tags);
        Assert.Empty(task.Subtasks);
        Assert.Empty(task.Times);
        Assert.Empty(task.Reminders);
    }

    [Fact]
    public void Edit_UpdatesFieldsAndValidatesTitle()
    {
        var task = new Task("Initial", "Old desc");
        var newDue = new DateTime(2026, 12, 25);

        task.Edit("  Updated  ", "New desc", TaskPriority.Low, newDue);

        Assert.Equal("Updated", task.Title);
        Assert.Equal("New desc", task.Description);
        Assert.Equal(TaskPriority.Low, task.Priority);
        Assert.Equal(newDue, task.DueDate);
        Assert.Throws<ArgumentException>(() => task.Edit(" ", "desc", TaskPriority.Medium, null));
    }

    [Fact]
    public void CompletionMethods_UpdateStatusAndIsCompleted()
    {
        var task = new Task("Test", null);

        task.Complete();
        Assert.Equal(TaskStatus.Completed, task.Status);
        Assert.True(task.IsCompleted);

        task.Reopen();
        Assert.Equal(TaskStatus.Open, task.Status);
        Assert.False(task.IsCompleted);

        task.SetCompletionStatus(true);
        Assert.True(task.IsCompleted);

        task.SetCompletionStatus(false);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void TagMethods_AddDeduplicateRemoveAndReplaceTags()
    {
        var task = new Task("Tagged", null);

        task.AddTag("  Work ");
        task.AddTag("work");
        task.AddTag("Urgent");

        Assert.Equal(2, task.Tags.Count);
        Assert.True(task.RemoveTag("WORK"));
        Assert.False(task.RemoveTag("missing"));
        Assert.Single(task.Tags);
        Assert.Equal("Urgent", task.Tags[0].Name);

        task.SetTags(["Alpha", "alpha", "Beta"]);
        Assert.Equal(2, task.Tags.Count);
        Assert.Equal(["Alpha", "Beta"], task.Tags.Select(t => t.Name));
    }

    [Fact]
    public void SubtasksTimeRemindersProjectAndSchedule_WorkAsExpected()
    {
        var task = new Task("Parent", null);
        var area = new Area("Career", "Work stuff");
        var project = new Project("Launch", "Q4 release", area);
        var schedule = new Schedule(new DateTime(2026, 12, 1), new DateTime(2026, 12, 10));

        task.AssignProject(project);
        task.SetSchedule(schedule);
        var subtask = task.AddSubtask("Step 1", "Details");
        task.AddTime(new DateTime(2026, 12, 2, 9, 0, 0), TimeSpan.FromMinutes(25), "Focus");
        task.AddTime(new DateTime(2026, 12, 2, 10, 0, 0), TimeSpan.FromMinutes(35), null);
        var reminder = task.AddReminder(new DateTime(2026, 12, 3, 8, 0, 0));

        Assert.Equal(project, task.Project);
        Assert.Equal(schedule, task.Schedule);
        Assert.Single(task.Subtasks);
        Assert.Equal(TimeSpan.FromMinutes(60), task.GetTotalTimeSpent());
        Assert.Single(task.Reminders);
        Assert.Equal(reminder, task.Reminders[0]);

        Assert.True(task.RemoveSubtask(subtask));
        Assert.Empty(task.Subtasks);
    }
}

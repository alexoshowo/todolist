using todolist.Models;

namespace todolist.Tests;

public class DomainModelsTests
{
    [Fact]
    public void Tag_TrimsNameAndRejectsWhitespace()
    {
        var tag = new Tag("  backend  ");
        Assert.Equal("backend", tag.Name);
        Assert.Equal("backend", tag.ToString());
        Assert.Throws<ArgumentException>(() => new Tag("  "));
    }

    [Fact]
    public void Area_ValidatesAndUpdatesNameAndDescription()
    {
        var area = new Area("  Health ", "Fitness");
        Assert.Equal("Health", area.Name);
        Assert.Equal("Fitness", area.Description);

        area.Rename("  Wellness ");
        area.ChangeDescription("Daily habits");
        Assert.Equal("Wellness", area.Name);
        Assert.Equal("Daily habits", area.Description);

        Assert.Throws<ArgumentException>(() => new Area("", "desc"));
        Assert.Throws<ArgumentException>(() => area.Rename("  "));
    }

    [Fact]
    public void Project_SupportsRenameAndMovingBetweenAreas()
    {
        var area1 = new Area("Work", "");
        var area2 = new Area("Personal", "");
        var project = new Project("  App ", "Description", area1);

        Assert.Equal("App", project.Name);
        Assert.Equal(area1, project.Area);

        project.Rename("App v2");
        project.MoveToArea(area2);
        project.ChangeDescription("Updated");

        Assert.Equal("App v2", project.Name);
        Assert.Equal(area2, project.Area);
        Assert.Equal("Updated", project.Description);
    }

    [Fact]
    public void Schedule_ValidatesEndAfterStartAndChecksHasStarted()
    {
        var start = new DateTime(2026, 12, 10, 9, 0, 0);
        var end = new DateTime(2026, 12, 10, 17, 0, 0);

        Assert.Throws<ArgumentException>(() => new Schedule(end, start));

        var schedule = new Schedule(start, end);
        Assert.False(schedule.HasStarted(start.AddMinutes(-1)));
        Assert.True(schedule.HasStarted(start));

        var newStart = start.AddDays(1);
        schedule.Reschedule(newStart, null);
        Assert.Equal(newStart, schedule.PlannedStart);
        Assert.Null(schedule.PlannedEnd);
    }

    [Fact]
    public void Time_ValidatesPositiveDurationAndAccumulates()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Time(DateTime.Now, TimeSpan.Zero, "note"));

        var entry = new Time(DateTime.Now, TimeSpan.FromMinutes(15), "Initial");
        entry.AddDuration(TimeSpan.FromMinutes(30));
        entry.ChangeNote("Updated note");

        Assert.Equal(TimeSpan.FromMinutes(45), entry.Duration);
        Assert.Equal("Updated note", entry.Note);
        Assert.Throws<ArgumentOutOfRangeException>(() => entry.AddDuration(TimeSpan.FromMinutes(-5)));
    }

    [Fact]
    public void Reminder_EvaluatesDueStateAndReschedules()
    {
        var remindAt = new DateTime(2026, 12, 5, 10, 0, 0);
        var reminder = new Reminder(remindAt);

        Assert.False(reminder.IsDue(remindAt.AddMinutes(-1)));
        Assert.True(reminder.IsDue(remindAt));

        reminder.MarkAsSent();
        Assert.True(reminder.IsSent);
        Assert.False(reminder.IsDue(remindAt.AddMinutes(5)));

        var nextTime = remindAt.AddHours(2);
        reminder.Reschedule(nextTime);
        Assert.False(reminder.IsSent);
        Assert.Equal(nextTime, reminder.RemindAt);
        Assert.True(reminder.IsDue(nextTime));
    }

    [Fact]
    public void AreaAndProject_ShareINamedItemBehavior()
    {
        List<INamedItem> items =
        [
            new Area("Work", "Job"),
            new Project("API", "Backend")
        ];

        foreach (INamedItem item in items)
        {
            item.Rename($"{item.Name} Updated");
            item.ChangeDescription("Shared description");
        }

        Assert.Equal("Work Updated", items[0].Name);
        Assert.Equal("API Updated", items[1].Name);
        Assert.All(items, item => Assert.Equal("Shared description", item.Description));
    }

    [Fact]
    public void TaskAndSubtask_ImplementICompletableAndITimeTrackable()
    {
        var task = new todolist.Models.Task("Parent", null);
        var subtask = task.AddSubtask("Child");

        List<ICompletable> completables = [task, subtask];
        foreach (ICompletable completable in completables)
        {
            completable.Complete();
        }
        Assert.All(completables, c => Assert.True(c.IsCompleted));

        List<ITimeTrackable> trackables = [task, subtask];
        foreach (ITimeTrackable trackable in trackables)
        {
            trackable.AddTime(new DateTime(2026, 12, 2, 10, 0, 0), TimeSpan.FromMinutes(20));
        }
        Assert.All(trackables, t => Assert.Equal(TimeSpan.FromMinutes(20), t.GetTotalTimeSpent()));
    }
}

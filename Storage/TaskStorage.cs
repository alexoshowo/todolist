namespace todolist;

public abstract class TaskStorage
{
    public abstract List<Task> Load();
    public abstract void Save(IEnumerable<Task> tasks);
}

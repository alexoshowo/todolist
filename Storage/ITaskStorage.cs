using Task = todolist.Models.Task;

namespace todolist.Storage;

public interface ITaskStorage
{
    List<Task> Load();
    void Save(IEnumerable<Task> tasks);
}

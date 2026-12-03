using System.Text.Json;
using Task = todolist.Models.Task;

namespace todolist.Storage;

public sealed class JsonTaskStorage : ITaskStorage
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonTaskStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Task> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Task>();
        }

        string json = File.ReadAllText(_filePath);
        List<Task>? tasks = JsonSerializer.Deserialize<List<Task>>(json, _options);

        return tasks ?? new List<Task>();
    }

    public void Save(IEnumerable<Task> tasks)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(tasks, _options);
        File.WriteAllText(_filePath, json);
    }
}

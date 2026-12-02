using System.Text.Json;

namespace todolist;

public sealed class JsonTaskStorage : TaskStorage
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

    public override List<Task> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Task>();
        }

        string json = File.ReadAllText(_filePath);
        List<Task>? tasks = JsonSerializer.Deserialize<List<Task>>(json, _options);

        return tasks ?? new List<Task>();
    }

    public override void Save(IEnumerable<Task> tasks)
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

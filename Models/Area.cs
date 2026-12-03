using System.Text.Json.Serialization;

namespace todolist.Models;

public sealed class Area : INamedItem
{
    public string Name { get; private set; }
    public string Description { get; private set; }

    [JsonConstructor]
    public Area(string name, string description)
    {
        Name = RequireName(name);
        Description = description ?? string.Empty;
    }

    public void Rename(string newName)
    {
        Name = RequireName(newName);
    }

    public void ChangeDescription(string newDescription)
    {
        Description = newDescription ?? string.Empty;
    }

    private static string RequireName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("An area name is required.", nameof(name));
        }

        return name.Trim();
    }
}

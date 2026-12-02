using System.Text.Json.Serialization;

namespace todolist;

/// <summary>Groups projects by a broad part of a person's life or work.</summary>
public sealed class Area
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

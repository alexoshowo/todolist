using System.Text.Json.Serialization;

namespace todolist;

/// <summary>A named group of related tasks, optionally organized under an area.</summary>
public sealed class Project
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Area? Area { get; private set; }

    [JsonConstructor]
    public Project(string name, string description, Area? area = null)
    {
        Name = RequireName(name);
        Description = description ?? string.Empty;
        Area = area;
    }

    public void Rename(string newName)
    {
        Name = RequireName(newName);
    }

    public void MoveToArea(Area? newArea)
    {
        Area = newArea;
    }

    public void ChangeDescription(string newDescription)
    {
        Description = newDescription ?? string.Empty;
    }

    private static string RequireName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A project name is required.", nameof(name));
        }

        return name.Trim();
    }
}

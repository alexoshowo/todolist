namespace todolist;

/// <summary>
/// Represents one short label attached to a task.
/// The tag name is trimmed when the tag is created.
/// </summary>
public sealed class Tag
{
    public string Name { get; }

    public Tag(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A tag name is required.", nameof(name));
        }

        Name = name.Trim();
    }

    public override string ToString()
    {
        return Name;
    }
}

namespace todolist.Models;

public interface INamedItem
{
    string Name { get; }
    string Description { get; }
    void Rename(string newName);
    void ChangeDescription(string newDescription);
}

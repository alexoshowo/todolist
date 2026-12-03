namespace todolist.Models;

public interface ICompletable
{
    bool IsCompleted { get; }
    void Complete();
    void Reopen();
    void SetCompletionStatus(bool isCompleted);
}

namespace todolist.Services;

public interface IAppLogger
{
    void Info(string message);
    void Error(string message);
}

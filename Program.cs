using System.Globalization;
using System.Text.Json;

namespace todolist;

internal static class Program
{
    private static void Main()
    {
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        string taskFilePath = Path.Combine(dataDirectory, "tasks.json");
        string logFilePath = Path.Combine(dataDirectory, "task-manager.log");

        TaskStorage storage = new JsonTaskStorage(taskFilePath);
        AppLogger logger = new AppLogger(logFilePath);
        TaskService service;

        try
        {
            List<Task> savedTasks = storage.Load();
            service = new TaskService(storage, savedTasks);
            logger.Info($"Application started; loaded {service.GetAllTasks().Count} task(s).");
        }
        catch (Exception exception) when (
            exception is IOException ||
            exception is JsonException ||
            exception is UnauthorizedAccessException)
        {
            service = new TaskService(storage);
            logger.Error($"Could not load tasks: {exception.Message}");
            Console.WriteLine("Saved tasks could not be loaded. Starting with an empty list.");
            Pause();
        }

        RunMenu(service, logger);
    }

    private static void RunMenu(TaskService service, AppLogger logger)
    {
        bool isRunning = true;

        while (isRunning)
        {
            ClearScreen();

            Console.WriteLine("=== TASK TRACKER ===");
            Console.WriteLine("1. Show all tasks");
            Console.WriteLine("2. Add task");
            Console.WriteLine("3. Manage task");
            Console.WriteLine("4. Search tasks");
            Console.WriteLine("5. Show open tasks");
            Console.WriteLine("6. Show completed tasks");
            Console.WriteLine("0. Save and exit");
            Console.Write("\nSelect an option: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowTasks(service);
                        break;

                    case "2":
                        AddTask(service);
                        Save(service, logger);
                        break;

                    case "3":
                        ManageTask(service, logger);
                        break;

                    case "4":
                        SearchTasks(service);
                        break;

                    case "5":
                        ShowTasks(service, TaskStatus.Open);
                        break;

                    case "6":
                        ShowTasks(service, TaskStatus.Completed);
                        break;

                    case "0":
                        Save(service, logger);
                        logger.Info("Application closed.");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
            catch (Exception exception) when (
                exception is ArgumentException ||
                exception is IOException ||
                exception is UnauthorizedAccessException)
            {
                Console.WriteLine($"\nError: {exception.Message}");
                logger.Error(exception.Message);
                Pause();
            }
        }
    }

    private static void ShowTasks(TaskService service, TaskStatus? statusFilter = null)
    {
        ClearScreen();

        IReadOnlyList<Task> tasks = statusFilter.HasValue
            ? service.GetTasksByStatus(statusFilter.Value)
            : service.GetAllTasks();

        string heading = statusFilter switch
        {
            TaskStatus.Open => "=== OPEN TASKS ===",
            TaskStatus.Completed => "=== COMPLETED TASKS ===",
            _ => "=== YOUR TASKS ==="
        };

        Console.WriteLine($"{heading}\n");

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
        }
        else
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                Task task = tasks[i];
                string status = task.IsCompleted ? "[DONE]" : "[OPEN]";
                string due = task.DueDate.HasValue ? task.DueDate.Value.ToString("yyyy-MM-dd") : "None";
                string tags = task.Tags.Count > 0 ? string.Join(", ", task.Tags) : "None";

                Console.WriteLine($"{i + 1}. {status} {task.Title} ({task.Priority})");
                Console.WriteLine($"   Due date: {due} | Tags: {tags}");
                Console.WriteLine($"   Description: {(string.IsNullOrWhiteSpace(task.Description) ? "None" : task.Description)}");

                if (task.Subtasks.Count > 0)
                {
                    Console.WriteLine($"   Subtasks: {task.Subtasks.Count}");
                }

                if (task.Times.Count > 0)
                {
                    Console.WriteLine($"   Time spent: {task.GetTotalTimeSpent():hh\\:mm}");
                }

                Console.WriteLine();
            }
        }

        Pause();
    }

    private static void AddTask(TaskService service)
    {
        ClearScreen();
        Console.WriteLine("=== ADD TASK ===\n");

        Console.Write("Title: ");
        string title = ReadLineOrEmpty();

        Console.Write("Description: ");
        string description = ReadLineOrEmpty();

        TaskPriority priority = ReadPriority();
        DateTime? dueDate = ReadDueDate();
        List<string> tagNames = ReadTags();

        service.AddTask(title, description, priority, dueDate, tagNames);
        Console.WriteLine("\nTask added successfully.");
        Pause();
    }

    private static void ManageTask(TaskService service, AppLogger logger)
    {
        ClearScreen();

        IReadOnlyList<Task> tasks = service.GetAllTasks();
        Console.WriteLine("=== MANAGE TASK ===\n");

        if (tasks.Count == 0)
        {
            Console.WriteLine("There are no tasks to manage.");
            Pause();
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            string status = tasks[i].IsCompleted ? "[DONE]" : "[OPEN]";
            Console.WriteLine($"{i + 1}. {status} {tasks[i].Title}");
        }

        Console.Write("\nSelect task number: ");
        if (!int.TryParse(Console.ReadLine(), out int selection))
        {
            Console.WriteLine("Please enter a valid number.");
            Pause();
            return;
        }

        int index = selection - 1;
        if (index < 0 || index >= tasks.Count)
        {
            Console.WriteLine("Task does not exist.");
            Pause();
            return;
        }

        Task selectedTask = tasks[index];
        bool managing = true;

        while (managing)
        {
            ClearScreen();

            Console.WriteLine($"=== {selectedTask.Title} ===");
            Console.WriteLine($"Status: {selectedTask.Status} | Priority: {selectedTask.Priority}");
            Console.WriteLine($"Due: {(selectedTask.DueDate.HasValue ? selectedTask.DueDate.Value.ToString("yyyy-MM-dd") : "None")}");
            Console.WriteLine($"Tags: {(selectedTask.Tags.Count > 0 ? string.Join(", ", selectedTask.Tags) : "None")}");
            Console.WriteLine("\n1. Complete / Reopen");
            Console.WriteLine("2. Edit task");
            Console.WriteLine("3. Add subtask");
            Console.WriteLine("4. Log time");
            Console.WriteLine("5. Add reminder");
            Console.WriteLine("6. Delete task");
            Console.WriteLine("0. Back");
            Console.Write("\nSelect an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    service.SetCompletionStatus(selectedTask, !selectedTask.IsCompleted);
                    Save(service, logger);
                    Console.WriteLine("Task status updated.");
                    Pause();
                    break;

                case "2":
                    EditTask(service, selectedTask);
                    Save(service, logger);
                    break;

                case "3":
                    AddSubtask(selectedTask);
                    Save(service, logger);
                    break;

                case "4":
                    LogTime(selectedTask);
                    Save(service, logger);
                    break;

                case "5":
                    AddReminder(selectedTask);
                    Save(service, logger);
                    break;

                case "6":
                    service.DeleteTask(selectedTask);
                    Save(service, logger);
                    Console.WriteLine("Task deleted.");
                    Pause();
                    managing = false;
                    break;

                case "0":
                    managing = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    private static void EditTask(TaskService service, Task task)
    {
        ClearScreen();
        Console.WriteLine("=== EDIT TASK ===\n");

        Console.Write($"New title ({task.Title}): ");
        string? titleInput = Console.ReadLine();
        string newTitle = string.IsNullOrWhiteSpace(titleInput) ? task.Title : titleInput;

        Console.Write($"New description ({task.Description}): ");
        string? descriptionInput = Console.ReadLine();
        string newDescription = string.IsNullOrEmpty(descriptionInput) ? task.Description : descriptionInput;

        Console.Write($"Priority (low/medium/high, blank to keep {task.Priority}): ");
        string? priorityInput = Console.ReadLine();
        TaskPriority newPriority = string.IsNullOrWhiteSpace(priorityInput)
            ? task.Priority
            : ParsePriority(priorityInput);

        string currentDue = task.DueDate.HasValue ? task.DueDate.Value.ToString("yyyy-MM-dd") : "None";
        Console.Write($"New due date (YYYY-MM-DD, blank to keep {currentDue}): ");
        string? dateInput = Console.ReadLine();
        DateTime? newDueDate = string.IsNullOrWhiteSpace(dateInput)
            ? task.DueDate
            : ParseDueDate(dateInput);

        Console.Write($"New tags (comma-separated, blank to keep current): ");
        string? tagsInput = Console.ReadLine();
        IEnumerable<string>? newTags = string.IsNullOrWhiteSpace(tagsInput)
            ? null
            : ParseTags(tagsInput);

        service.UpdateTask(task, newTitle, newDescription, newPriority, newDueDate, newTags);
        Console.WriteLine("\nTask updated successfully.");
        Pause();
    }

    private static void AddSubtask(Task task)
    {
        Console.Write("Subtask title: ");
        string title = ReadLineOrEmpty();
        Console.Write("Subtask description (optional): ");
        string description = ReadLineOrEmpty();

        task.AddSubtask(title, description);
        Console.WriteLine("Subtask added.");
        Pause();
    }

    private static void LogTime(Task task)
    {
        Console.Write("Duration in minutes: ");
        if (!int.TryParse(Console.ReadLine(), out int minutes) || minutes <= 0)
        {
            throw new ArgumentException("Duration must be a positive number of minutes.");
        }

        Console.Write("Note (optional): ");
        string note = ReadLineOrEmpty();

        task.AddTime(DateTime.Now, TimeSpan.FromMinutes(minutes), note);
        Console.WriteLine("Time entry logged.");
        Pause();
    }

    private static void AddReminder(Task task)
    {
        Console.Write("Remind at (YYYY-MM-DD HH:MM): ");
        string input = ReadLineOrEmpty();

        if (!DateTime.TryParseExact(
            input.Trim(),
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime remindAt))
        {
            throw new ArgumentException("Enter a valid date and time in YYYY-MM-DD HH:MM format.");
        }

        task.AddReminder(remindAt);
        Console.WriteLine("Reminder added.");
        Pause();
    }

    private static void SearchTasks(TaskService service)
    {
        ClearScreen();
        Console.WriteLine("=== SEARCH TASKS ===\n");
        Console.Write("Search text: ");
        string searchText = ReadLineOrEmpty();

        List<Task> matchingTasks = service.Search(searchText);
        if (matchingTasks.Count == 0)
        {
            Console.WriteLine("\nNo matching tasks.");
        }
        else
        {
            Console.WriteLine();
            foreach (Task task in matchingTasks)
            {
                Console.WriteLine(task);
            }
        }

        Pause();
    }

    private static TaskPriority ReadPriority()
    {
        Console.Write("Priority (low/medium/high, default medium): ");
        string input = ReadLineOrEmpty();
        if (string.IsNullOrWhiteSpace(input))
        {
            return TaskPriority.Medium;
        }

        return ParsePriority(input);
    }

    private static TaskPriority ParsePriority(string input)
    {
        return input.Trim().ToLowerInvariant() switch
        {
            "low" => TaskPriority.Low,
            "medium" => TaskPriority.Medium,
            "high" => TaskPriority.High,
            _ => throw new ArgumentException("Priority must be low, medium, or high.")
        };
    }

    private static DateTime? ReadDueDate()
    {
        Console.Write("Due date (YYYY-MM-DD, or blank): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        return ParseDueDate(input);
    }

    private static DateTime ParseDueDate(string input)
    {
        if (DateTime.TryParseExact(
            input.Trim(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime parsedDate))
        {
            return parsedDate.Date;
        }

        throw new ArgumentException("Enter a valid date in YYYY-MM-DD format.");
    }

    private static List<string> ReadTags()
    {
        Console.Write("Tags (comma-separated, or blank): ");
        return ParseTags(ReadLineOrEmpty());
    }

    private static List<string> ParseTags(string input)
    {
        List<string> tagNames = new List<string>();
        foreach (string part in input.Split(','))
        {
            string trimmed = part.Trim();
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                tagNames.Add(trimmed);
            }
        }

        return tagNames;
    }

    private static string ReadLineOrEmpty()
    {
        return Console.ReadLine() ?? string.Empty;
    }

    private static void Save(TaskService service, AppLogger logger)
    {
        service.Save();
        logger.Info($"Saved {service.GetAllTasks().Count} task(s).");
    }

    private static void ClearScreen()
    {
        if (!Console.IsOutputRedirected)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
            }
        }
    }

    private static void Pause()
    {
        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
}

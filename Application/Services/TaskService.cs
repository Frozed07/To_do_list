using TodoList.Application.Exceptions;
using TodoList.Domain.Entities;
using TodoList.Domain.Repositories;

namespace TodoList.Application.Services;

public class TaskService
{
    private const int MaxTitleLength = 200;
    private const int MaxDescriptionLength = 1000;

    private readonly ITaskRepository _tasks;

    public TaskService(ITaskRepository tasks)
    {
        _tasks = tasks;
    }

    public IReadOnlyList<TodoTask> GetTasks(int userId)
    {
        return _tasks.GetByUser(userId);
    }

    public TodoTask Get(int id, int userId)
    {
        return GetOwnedTask(id, userId);
    }

    public TodoTask Create(int userId, string? title, string? description)
    {
        var task = new TodoTask
        {
            UserId = userId,
            Title = NormalizeTitle(title),
            Description = NormalizeDescription(description),
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        task.Id = _tasks.Add(task);
        return task;
    }

    public void Update(int id, int userId, string? title, string? description, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, userId);
        task.Title = NormalizeTitle(title);
        task.Description = NormalizeDescription(description);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

    public void SetDone(int id, int userId, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, userId);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

    public void Delete(int id, int userId)
    {
        if (!_tasks.Delete(id, userId))
        {
            throw new NotFoundException("Задача не найдена.");
        }
    }

    private TodoTask GetOwnedTask(int id, int userId)
    {
        TodoTask? task = _tasks.FindById(id);

        if (task is null || task.UserId != userId)
        {
            throw new NotFoundException("Задача не найдена.");
        }

        return task;
    }

    private static string NormalizeTitle(string? title)
    {
        title = (title ?? string.Empty).Trim();

        if (title.Length == 0)
        {
            throw new ValidationException("Название задачи не может быть пустым.");
        }

        if (title.Length > MaxTitleLength)
        {
            throw new ValidationException($"Название задачи не должно превышать {MaxTitleLength} символов.");
        }

        return title;
    }

    private static string NormalizeDescription(string? description)
    {
        description = (description ?? string.Empty).Trim();

        if (description.Length > MaxDescriptionLength)
        {
            throw new ValidationException($"Описание не должно превышать {MaxDescriptionLength} символов.");
        }

        return description;
    }
}

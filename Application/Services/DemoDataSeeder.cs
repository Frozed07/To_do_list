using TodoList.Application.Abstractions;
using TodoList.Domain.Entities;
using TodoList.Domain.Repositories;

namespace TodoList.Application.Services;

public class DemoDataSeeder
{
    public const string DemoLogin = "demo";
    public const string DemoPassword = "demo123";

    private readonly IUserRepository _users;
    private readonly ITaskRepository _tasks;
    private readonly IPasswordHasher _hasher;

    public DemoDataSeeder(IUserRepository users, ITaskRepository tasks, IPasswordHasher hasher)
    {
        _users = users;
        _tasks = tasks;
        _hasher = hasher;
    }

    public void Seed()
    {
        if (_users.FindByLogin(DemoLogin) is not null)
        {
            return;
        }

        var user = new User
        {
            Login = DemoLogin,
            PasswordHash = _hasher.Hash(DemoPassword),
            CreatedAt = DateTime.Now
        };

        user.Id = _users.Add(user);

        _tasks.Add(new TodoTask
        {
            UserId = user.Id,
            Title = "Изучить HttpListener",
            Description = "Разобраться с префиксами, контекстом и ответами",
            CreatedAt = DateTime.Now
        });

        _tasks.Add(new TodoTask
        {
            UserId = user.Id,
            Title = "Сделать CRUD в Web",
            Description = "GET, POST, PUT, DELETE и парсинг JSON",
            CreatedAt = DateTime.Now
        });

        _tasks.Add(new TodoTask
        {
            UserId = user.Id,
            Title = "Проверить API в Postman",
            Description = "Коллекция лежит в Web/Postman",
            CreatedAt = DateTime.Now
        });
    }
}

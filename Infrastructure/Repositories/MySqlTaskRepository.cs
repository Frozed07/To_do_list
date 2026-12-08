using MySqlConnector;
using TodoList.Domain.Entities;
using TodoList.Domain.Repositories;
using TodoList.Infrastructure.Data;

namespace TodoList.Infrastructure.Repositories;

public class MySqlTaskRepository : ITaskRepository
{
    private const string SelectColumns = "`task_id`, `user_id`, `title`, `description`, `is_done`, `created_at`";

    private readonly MySqlConnectionFactory _factory;

    public MySqlTaskRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public IReadOnlyList<TodoTask> GetByUser(int userId)
    {
        var result = new List<TodoTask>();

        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `tasks` WHERE `user_id` = @userId ORDER BY `created_at` DESC, `task_id` DESC",
            connection);
        command.Parameters.AddWithValue("@userId", userId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    public TodoTask? FindById(int id)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `tasks` WHERE `task_id` = @id LIMIT 1",
            connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Add(TodoTask task)
    {
        using var connection = _factory.Create();
        connection.Open();

        using (var command = new MySqlCommand(
            "INSERT INTO `tasks` (`user_id`, `title`, `description`, `is_done`, `created_at`) " +
            "VALUES (@userId, @title, @description, @isDone, @createdAt)",
            connection))
        {
            command.Parameters.AddWithValue("@userId", task.UserId);
            command.Parameters.AddWithValue("@title", task.Title);
            command.Parameters.AddWithValue("@description", task.Description);
            command.Parameters.AddWithValue("@isDone", task.IsDone);
            command.Parameters.AddWithValue("@createdAt", task.CreatedAt);
            command.ExecuteNonQuery();
        }

        using var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    public void Update(TodoTask task)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            "UPDATE `tasks` SET `title` = @title, `description` = @description, `is_done` = @isDone " +
            "WHERE `task_id` = @id AND `user_id` = @userId",
            connection);
        command.Parameters.AddWithValue("@title", task.Title);
        command.Parameters.AddWithValue("@description", task.Description);
        command.Parameters.AddWithValue("@isDone", task.IsDone);
        command.Parameters.AddWithValue("@id", task.Id);
        command.Parameters.AddWithValue("@userId", task.UserId);
        command.ExecuteNonQuery();
    }

    public bool Delete(int id, int userId)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            "DELETE FROM `tasks` WHERE `task_id` = @id AND `user_id` = @userId",
            connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@userId", userId);

        return command.ExecuteNonQuery() > 0;
    }

    private static TodoTask Map(MySqlDataReader reader)
    {
        return new TodoTask
        {
            Id = reader.GetInt32(0),
            UserId = reader.GetInt32(1),
            Title = reader.GetString(2),
            Description = reader.GetString(3),
            IsDone = reader.GetBoolean(4),
            CreatedAt = reader.GetDateTime(5)
        };
    }
}

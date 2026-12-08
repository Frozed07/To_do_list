using MySqlConnector;

namespace TodoList.Infrastructure.Data;

public class DbInitializer
{
    private readonly MySqlConnectionFactory _factory;

    public DbInitializer(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public void EnsureCreated()
    {
        var builder = new MySqlConnectionStringBuilder(_factory.ConnectionString);
        string database = builder.Database;

        if (string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException("В строке подключения не указана база данных.");
        }

        if (database.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
        {
            throw new InvalidOperationException("Недопустимое имя базы данных.");
        }

        builder.Database = string.Empty;

        using (var connection = new MySqlConnection(builder.ConnectionString))
        {
            connection.Open();
            Execute(connection, $"CREATE DATABASE IF NOT EXISTS `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
        }

        using (var connection = _factory.Create())
        {
            connection.Open();

            Execute(connection, """
                CREATE TABLE IF NOT EXISTS `users` (
                    `user_id` INT NOT NULL AUTO_INCREMENT,
                    `login` VARCHAR(50) NOT NULL,
                    `password_hash` VARCHAR(255) NOT NULL,
                    `created_at` DATETIME NOT NULL,
                    PRIMARY KEY (`user_id`),
                    UNIQUE KEY `ux_users_login` (`login`)
                ) ENGINE=InnoDB;
                """);

            Execute(connection, """
                CREATE TABLE IF NOT EXISTS `tasks` (
                    `task_id` INT NOT NULL AUTO_INCREMENT,
                    `user_id` INT NOT NULL,
                    `title` VARCHAR(200) NOT NULL,
                    `description` VARCHAR(1000) NOT NULL DEFAULT '',
                    `is_done` TINYINT(1) NOT NULL DEFAULT 0,
                    `created_at` DATETIME NOT NULL,
                    PRIMARY KEY (`task_id`),
                    KEY `ix_tasks_user` (`user_id`),
                    CONSTRAINT `fk_tasks_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
                ) ENGINE=InnoDB;
                """);
        }
    }

    private static void Execute(MySqlConnection connection, string sql)
    {
        using var command = new MySqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}

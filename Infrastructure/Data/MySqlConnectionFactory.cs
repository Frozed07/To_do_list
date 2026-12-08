using MySqlConnector;

namespace TodoList.Infrastructure.Data;

public class MySqlConnectionFactory
{
    public const string DefaultConnectionString =
        "Server=localhost;Port=3306;User ID=root;Password=root;Database=todo_list;" +
        "CharacterSet=utf8mb4;AllowPublicKeyRetrieval=true;SslMode=Preferred;";

    public MySqlConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Строка подключения не может быть пустой.", nameof(connectionString));
        }

        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public MySqlConnection Create()
    {
        return new MySqlConnection(ConnectionString);
    }
}

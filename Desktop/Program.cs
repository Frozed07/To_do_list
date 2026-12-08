using TodoList.Application.Security;
using TodoList.Application.Services;
using TodoList.Infrastructure.Data;
using TodoList.Infrastructure.Repositories;

namespace TodoList.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        var connectionFactory = new MySqlConnectionFactory(MySqlConnectionFactory.DefaultConnectionString);
        new DbInitializer(connectionFactory).EnsureCreated();

        var userRepository = new MySqlUserRepository(connectionFactory);
        var taskRepository = new MySqlTaskRepository(connectionFactory);
        var passwordHasher = new PasswordHasher();

        var authService = new AuthService(userRepository, passwordHasher);
        var taskService = new TaskService(taskRepository);

        new DemoDataSeeder(userRepository, taskRepository, passwordHasher).Seed();

        using var loginForm = new LoginForm(authService);

        if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser is null)
        {
            return;
        }

        System.Windows.Forms.Application.Run(new TasksForm(taskService, loginForm.LoggedInUser));
    }
}

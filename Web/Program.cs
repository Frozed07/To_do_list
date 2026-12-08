using TodoList.Application.Security;
using TodoList.Application.Services;
using TodoList.Infrastructure.Data;
using TodoList.Infrastructure.Repositories;
using TodoList.Web;

var connectionFactory = new MySqlConnectionFactory(MySqlConnectionFactory.DefaultConnectionString);
new DbInitializer(connectionFactory).EnsureCreated();

var userRepository = new MySqlUserRepository(connectionFactory);
var taskRepository = new MySqlTaskRepository(connectionFactory);
var passwordHasher = new PasswordHasher();

var authService = new AuthService(userRepository, passwordHasher);
var taskService = new TaskService(taskRepository);

new DemoDataSeeder(userRepository, taskRepository, passwordHasher).Seed();

var server = new ApiServer(authService, taskService);
await server.RunAsync("http://localhost:8080/");

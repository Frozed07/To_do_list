using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TodoList.Application.Exceptions;
using TodoList.Application.Services;
using TodoList.Domain.Entities;
using TodoList.Web.Contracts;

namespace TodoList.Web;

public sealed class ApiServer
{
    private const string TasksPath = "/api/tasks/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly AuthService _authService;
    private readonly TaskService _taskService;
    private readonly TokenStore _tokens = new();
    private readonly HttpListener _listener = new();

    public ApiServer(AuthService authService, TaskService taskService)
    {
        _authService = authService;
        _taskService = taskService;
    }

    public async Task RunAsync(string prefix)
    {
        _listener.Prefixes.Add(prefix);
        _listener.Start();

        Console.WriteLine($"API запущен: {prefix}");
        Console.WriteLine("Демо-доступ: demo / demo123");
        Console.WriteLine("Остановить: Ctrl+C");
        Console.WriteLine();

        while (true)
        {
            HttpListenerContext context = await _listener.GetContextAsync();
            _ = Task.Run(() => HandleAsync(context));
        }
    }

    private async Task HandleAsync(HttpListenerContext context)
    {
        try
        {
            HttpListenerRequest request = context.Request;
            string method = request.HttpMethod.ToUpperInvariant();
            string path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/');

            if (path.Length == 0)
            {
                path = "/";
            }

            if (method == "OPTIONS")
            {
                WriteEmpty(context, 204);
                return;
            }

            if (method == "POST" && path == "/api/auth/register")
            {
                await RegisterAsync(context);
                return;
            }

            if (method == "POST" && path == "/api/auth/login")
            {
                await LoginAsync(context);
                return;
            }

            int? userId = Authorize(context);

            if (userId is null)
            {
                WriteJson(context, 401, new ErrorResponse(
                    "Требуется авторизация. Передайте заголовок Authorization: Bearer <token>."));
                return;
            }

            if (method == "GET" && path == "/api/tasks")
            {
                GetTasks(context, userId.Value);
                return;
            }

            if (method == "POST" && path == "/api/tasks")
            {
                await CreateTaskAsync(context, userId.Value);
                return;
            }

            if (path.StartsWith(TasksPath, StringComparison.Ordinal)
                && int.TryParse(path[TasksPath.Length..], out int taskId))
            {
                if (method == "GET")
                {
                    GetTask(context, userId.Value, taskId);
                    return;
                }

                if (method == "PUT")
                {
                    await UpdateTaskAsync(context, userId.Value, taskId);
                    return;
                }

                if (method == "DELETE")
                {
                    _taskService.Delete(taskId, userId.Value);
                    WriteEmpty(context, 204);
                    return;
                }
            }

            WriteJson(context, 404, new ErrorResponse("Маршрут не найден."));
        }
        catch (ValidationException ex)
        {
            WriteJson(context, 400, new ErrorResponse(ex.Message));
        }
        catch (AuthException ex)
        {
            WriteJson(context, 401, new ErrorResponse(ex.Message));
        }
        catch (NotFoundException ex)
        {
            WriteJson(context, 404, new ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            WriteJson(context, 500, new ErrorResponse(ex.Message));
        }
    }

    private async Task RegisterAsync(HttpListenerContext context)
    {
        CredentialsRequest? body = await ReadBodyAsync<CredentialsRequest>(context);

        if (body is null)
        {
            WriteJson(context, 400, new ErrorResponse("Ожидается JSON с полями login и password."));
            return;
        }

        User user = _authService.Register(body.Login, body.Password);
        string token = _tokens.Create(user.Id);

        WriteJson(context, 201, new AuthResponse(token, user.Id, user.Login));
    }

    private async Task LoginAsync(HttpListenerContext context)
    {
        CredentialsRequest? body = await ReadBodyAsync<CredentialsRequest>(context);

        if (body is null)
        {
            WriteJson(context, 400, new ErrorResponse("Ожидается JSON с полями login и password."));
            return;
        }

        User user = _authService.Login(body.Login, body.Password);
        string token = _tokens.Create(user.Id);

        WriteJson(context, 200, new AuthResponse(token, user.Id, user.Login));
    }

    private void GetTasks(HttpListenerContext context, int userId)
    {
        List<TaskResponse> tasks = _taskService.GetTasks(userId).Select(ToResponse).ToList();
        WriteJson(context, 200, tasks);
    }

    private void GetTask(HttpListenerContext context, int userId, int taskId)
    {
        TodoTask task = _taskService.Get(taskId, userId);
        WriteJson(context, 200, ToResponse(task));
    }

    private async Task CreateTaskAsync(HttpListenerContext context, int userId)
    {
        TaskRequest? body = await ReadBodyAsync<TaskRequest>(context);

        if (body is null)
        {
            WriteJson(context, 400, new ErrorResponse("Ожидается JSON с полями title и description."));
            return;
        }

        TodoTask task = _taskService.Create(userId, body.Title, body.Description);
        WriteJson(context, 201, ToResponse(task));
    }

    private async Task UpdateTaskAsync(HttpListenerContext context, int userId, int taskId)
    {
        UpdateTaskRequest? body = await ReadBodyAsync<UpdateTaskRequest>(context);

        if (body is null)
        {
            WriteJson(context, 400, new ErrorResponse("Ожидается JSON с полями title, description и isDone."));
            return;
        }

        _taskService.Update(taskId, userId, body.Title, body.Description, body.IsDone);
        TodoTask task = _taskService.Get(taskId, userId);

        WriteJson(context, 200, ToResponse(task));
    }

    private int? Authorize(HttpListenerContext context)
    {
        string? header = context.Request.Headers["Authorization"];

        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return _tokens.GetUserId(header["Bearer ".Length..].Trim());
    }

    private static async Task<T?> ReadBodyAsync<T>(HttpListenerContext context) where T : class
    {
        using var reader = new StreamReader(
            context.Request.InputStream,
            context.Request.ContentEncoding ?? Encoding.UTF8);

        string text = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(text, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static TaskResponse ToResponse(TodoTask task)
    {
        return new TaskResponse(task.Id, task.Title, task.Description, task.IsDone, task.CreatedAt);
    }

    private static void WriteJson(HttpListenerContext context, int statusCode, object body)
    {
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(body, body.GetType(), JsonOptions);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength64 = data.Length;
        AddCorsHeaders(context);

        context.Response.OutputStream.Write(data, 0, data.Length);
        context.Response.Close();
    }

    private static void WriteEmpty(HttpListenerContext context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentLength64 = 0;
        AddCorsHeaders(context);
        context.Response.Close();
    }

    private static void AddCorsHeaders(HttpListenerContext context)
    {
        context.Response.Headers["Access-Control-Allow-Origin"] = "*";
        context.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization";
        context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
    }
}

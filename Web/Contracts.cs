namespace TodoList.Web.Contracts;

public record CredentialsRequest(string? Login, string? Password);

public record TaskRequest(string? Title, string? Description);

public record UpdateTaskRequest(string? Title, string? Description, bool IsDone);

public record AuthResponse(string Token, int UserId, string Login);

public record TaskResponse(int Id, string Title, string Description, bool IsDone, DateTime CreatedAt);

public record ErrorResponse(string Error);

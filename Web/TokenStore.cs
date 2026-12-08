using System.Collections.Concurrent;

namespace TodoList.Web;

public sealed class TokenStore
{
    private readonly ConcurrentDictionary<string, int> _tokens = new();

    public string Create(int userId)
    {
        string token = Guid.NewGuid().ToString("N");
        _tokens[token] = userId;
        return token;
    }

    public int? GetUserId(string token)
    {
        return _tokens.TryGetValue(token, out int userId) ? userId : null;
    }
}

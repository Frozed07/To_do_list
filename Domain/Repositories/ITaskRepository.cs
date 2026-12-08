using TodoList.Domain.Entities;

namespace TodoList.Domain.Repositories;

public interface ITaskRepository
{
    IReadOnlyList<TodoTask> GetByUser(int userId);

    TodoTask? FindById(int id);

    int Add(TodoTask task);

    void Update(TodoTask task);

    bool Delete(int id, int userId);
}

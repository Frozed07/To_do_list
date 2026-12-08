using TodoList.Domain.Entities;

namespace TodoList.Domain.Repositories;

public interface IUserRepository
{
    User? FindByLogin(string login);

    User? FindById(int id);

    bool LoginExists(string login);

    int Add(User user);
}

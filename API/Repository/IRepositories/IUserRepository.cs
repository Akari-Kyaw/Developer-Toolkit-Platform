using API.Models;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
    User? GetByEmail(string email);
    void Add(User user);
}
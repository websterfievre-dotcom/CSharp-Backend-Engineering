namespace User.API.Repository;
using User.API.Models;

public interface IUserRepository
{
    void Add(UserModel user);
    UserModel? GetByEmail(string Email);
}
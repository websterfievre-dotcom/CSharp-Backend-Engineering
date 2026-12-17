using User.API.Models;

namespace User.API.UseCases.Users.Create;

public interface ICreateUser
{
    void Execute(UserModel user);
}
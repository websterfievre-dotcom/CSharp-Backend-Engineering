using System.Net;
using User.API.Models;
using User.API.Repository;

namespace User.API.UseCases.Users.Create;

public class CreateUser : ICreateUser
{
    private readonly IUserRepository _repository;
    public CreateUser(IUserRepository repository)
    {
        _repository = repository;
    }

    public void Execute(UserModel user)
    {
        UserModel? existingUser = _repository.GetByEmail(user.Email!);
        if (existingUser != null) 
            throw new Exception("E-mail already exists");

        if (user.MaritalStatus != "single" && user.MaritalStatus != "married")
            throw new Exception("Marital status must be single or married");

        if (user.Phone!.Substring(0,4) == "+852" || user.AlternatePhone!.Substring(0,4) == "+852")
            throw new Exception("Service Unavailable for Hong Kong phone numbers");
        
        _repository.Add(user);
    }
}
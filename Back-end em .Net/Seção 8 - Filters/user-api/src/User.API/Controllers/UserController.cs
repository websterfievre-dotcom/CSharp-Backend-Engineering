using Microsoft.AspNetCore.Mvc;
using User.API.Models;
using User.API.UseCases.Users.Create;

namespace User.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly ICreateUser _createUser;
    public UserController(ICreateUser createUser)
    {
        _createUser = createUser;
    }

    [HttpPost]
    public IActionResult Create([FromBody] UserModel user)
    {
        _createUser.Execute(user);
        return Created("", new { message = "User created" });
    }  
}
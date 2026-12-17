using Microsoft.AspNetCore.Mvc;
using SchoolLogin.Models;
using SchoolLogin.Repositories;
using SchoolLogin.Services;

namespace SchoolLogin.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{

    [HttpPost]
    public ActionResult<string> Login([FromBody] Student student)
    {
        throw new NotImplementedException();
    }
}

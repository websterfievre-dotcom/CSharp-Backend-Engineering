using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolLogin.Controllers;

[ApiController]
[Route("[controller]")]
public class HomeController : ControllerBase
{    
    
    [HttpGet]  
    public ActionResult<string> Private()
    {
       throw new NotImplementedException();
    }
}

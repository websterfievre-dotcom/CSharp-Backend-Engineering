using Dashboard.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.API.Controllers;

[ApiController]
[Route("[controller]")]
public class DashboardController : ControllerBase
{
    private readonly DataService _service;
    public DashboardController(DataService service)
    {
        _service = service;
    }

}


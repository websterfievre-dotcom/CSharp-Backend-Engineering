using Microsoft.AspNetCore.Mvc;

namespace TrybeHotel.Controllers
{
    [ApiController]
    [Route("sample")]
    public class SampleController : Controller
    {
        
        [HttpGet]
        public IActionResult Get(){
            return Ok();
        }

    
    }
}
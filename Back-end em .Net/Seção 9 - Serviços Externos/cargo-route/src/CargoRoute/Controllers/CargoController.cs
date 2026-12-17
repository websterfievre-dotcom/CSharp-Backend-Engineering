using CargoRoute.DTOs;
using CargoRoute.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace CargoRoute.Controllers;

[ApiController]
[Route("[controller]")]
public class CargoController : ControllerBase
{
    private readonly ICalculateDistance _calculateDistance;
    public CargoController(ICalculateDistance calculateDistance)
    {
        _calculateDistance = calculateDistance;
    }
    
    [HttpPost("distance")]
    public async Task<IActionResult> PostDistance([FromBody] DistanceRequest distanceRequest){
        try
        {
            return Ok(await _calculateDistance.Execute(distanceRequest));
        }
        catch(Exception)
        {
            return BadRequest(new { Message = "Error on calculate" });
        }
        
    }
}